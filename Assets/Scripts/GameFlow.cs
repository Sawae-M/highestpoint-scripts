using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// UniTaskを使用してゲーム全体の進行を管理するスクリプト。
/// タイトル画面の表示、スタート入力の待機、ゲーム中のHUD表示、
/// ゲームオーバー後のハイスコア保存とリザルト表示を順番に行う。
/// リトライ入力を受け取ると、現在のシーンを再読み込みしてゲームを再開する。
/// </summary>
public class GameFlow : MonoBehaviour
{
    [SerializeField] UIManager ui;
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip buttonSound;

    async UniTaskVoid Start()
    {
        // このオブジェクトが消えたら「中止」になる合図。awaitに渡して、消えた後も動き続けるのを防ぐ
        CancellationToken token = destroyCancellationToken;

        if (ui == null)
        {
            Debug.LogError("GameFlow: UIManagerが設定されていません。", this);
            return;
        }

        if (ui.StartButton == null)
        {
            Debug.LogError("GameFlow: StartButtonがUIManagerに設定されていません。", ui);
            return;
        }

        if (ui.RetryButton == null)
        {
            Debug.LogError("GameFlow: RetryButtonがUIManagerに設定されていません。", ui);
            return;
        }

        // PlayerPrefs => ハイスコアを保存するための仕組み。初回起動時は0fを返す
        // ゲームを閉じても消えない小さなメモ帳
        // タイトル画面を表示・ハイスコア読み取り
        ui.ShowTitle(PlayerPrefs.GetFloat("HighScore", 0f));

        // スタートボタンが押されるか、スペースキーが押されるまで待つ
        await WaitButtonOrSpace(ui.StartButton, token);
        if (buttonSound) audioSource.PlayOneShot(buttonSound);

        // 1フレームだけ待つ(スタートの入力がプレイ操作として拾われないように)
        await UniTask.Yield(token);
        GameManager.IsPlaying = true;

        ui.ShowHUD();

        // ゲームオーバーになるまで待つ。IsGameOverがtrueになったら次に進む
        await UniTask.WaitUntil(() => GameManager.IsGameOver, cancellationToken: token);

        // 今回の距離
        float distance = GameManager.Distance;

        // ハイスコアを更新・Mathf.Max(A, B)で大きい方を返す
        float highScore = Mathf.Max(distance, PlayerPrefs.GetFloat("HighScore", 0f));

        // ハイスコアを保存
        PlayerPrefs.SetFloat("HighScore", highScore);
        PlayerPrefs.Save();

        // 1.5秒待って爆発をみせてからリザルト画面を表示
        await UniTask.Delay(1500, ignoreTimeScale: true, cancellationToken: token);
        ui.ShowResult(distance, highScore);
        await WaitButtonOrSpace(ui.RetryButton, token);

        if (buttonSound)
        {
            audioSource.PlayOneShot(buttonSound);

            // SEの長さだけ待つ
            await UniTask.Delay((int)(buttonSound.length * 1000), ignoreTimeScale: true, cancellationToken: token);
        }

        // 今のシーンを最初から読み直す
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    /// <summary>
    /// PC対応
    /// ボタンが押されるか、スペースキーが押されるまで待つ
    /// </summary>
    async UniTask WaitButtonOrSpace(Button button, CancellationToken token)
    {
        // 元のtokenとつながった、自分で止められる中止ボタン => cts
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(token);

        // UniTask.WhenAnyで、ボタンが押されるか、スペースキーが押されるまで待つ(どちらかが起きたら次に進む)
        await UniTask.WhenAny(
            button.OnClickAsync(cts.Token),
            UniTask.WaitUntil(() => Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame,
                              cancellationToken: cts.Token));

        // 待っていたもう片方をやめる
        cts.Cancel();
    }
}