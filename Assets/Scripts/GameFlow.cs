using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine.SceneManagement;

/// <summary>
/// UniTaskを用いたゲームフローの管理を行うクラス
/// </summary>
/// 
public class GameFlow : MonoBehaviour
{
    [SerializeField] UIManager ui;

    async UniTaskVoid Start()
    {
        CancellationToken token = destroyCancellationToken;

        ui.ShowHUD();
        await UniTask.WaitUntil(() => GameManager.IsGameOver, cancellationToken: token);

        float distance = GameManager.Distance;
        float highScore = Mathf.Max(distance, PlayerPrefs.GetFloat("HighScore", 0f));
        PlayerPrefs.SetFloat("HighScore", highScore);
        PlayerPrefs.Save();

        await UniTask.Delay(500, ignoreTimeScale: true, cancellationToken: token);
        ui.ShowResult(distance, highScore);

        await ui.RetryButton.OnClickAsync(token);

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
