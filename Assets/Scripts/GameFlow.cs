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
/// 
public class GameFlow : MonoBehaviour
{
    [SerializeField] UIManager ui;
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip buttonSound;

    async UniTaskVoid Start()
    {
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

        ui.ShowTitle(PlayerPrefs.GetFloat("HighScore", 0f));
        await WaitButtonOrSpace(ui.StartButton, token);
        if (buttonSound) audioSource.PlayOneShot(buttonSound);
        await UniTask.Yield(token);

        GameManager.IsPlaying = true;

        ui.ShowHUD();
        await UniTask.WaitUntil(() => GameManager.IsGameOver, cancellationToken: token);

        float distance = GameManager.Distance;
        float highScore = Mathf.Max(distance, PlayerPrefs.GetFloat("HighScore", 0f));
        PlayerPrefs.SetFloat("HighScore", highScore);
        PlayerPrefs.Save();

        await UniTask.Delay(1500, ignoreTimeScale: true, cancellationToken: token);
        ui.ShowResult(distance, highScore);
        await WaitButtonOrSpace(ui.RetryButton, token);

        if (buttonSound)
        {
            audioSource.PlayOneShot(buttonSound); // SEの長さだけ待つ
            await UniTask.Delay((int)(buttonSound.length * 1000), ignoreTimeScale: true, cancellationToken: token);
        }

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    /// <summary>
    /// PC対応
    /// ボタンが押されるか、スペースキーが押されるまで待つ
    /// </summary>
    async UniTask WaitButtonOrSpace(Button button, CancellationToken token)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(token);

        await UniTask.WhenAny(
            button.OnClickAsync(cts.Token),
            UniTask.WaitUntil(() => Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame,
                              cancellationToken: cts.Token));

        cts.Cancel();   // 待っていたもう片方をやめる
    }
}
