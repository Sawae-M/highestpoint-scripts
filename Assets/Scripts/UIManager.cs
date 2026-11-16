using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;
/// <summary>
/// ゲーム内のタイトル画面、プレイ中のHUD、リザルト画面の表示を管理するスクリプト。
/// 各画面の表示状態を切り替え、ハイスコアや距離などの情報をテキストに表示する。
/// UIManagerは空のGameObjectに追加して使用する。
/// </summary>
public class UIManager : MonoBehaviour
{
    [SerializeField] GameObject titlePanel; // タイトル画面のUI
    [SerializeField] TMP_Text titleHighScoreText; // タイトル画面のハイスコア表示
    [SerializeField] Button startButton; // スタートボタン
    [SerializeField] GameObject hudPanel; // プレイ中のUI
    [SerializeField] GameObject resultPanel; // リザルト画面のUI
    [SerializeField] TMP_Text distanceText;   // プレイ中の距離表示
    [SerializeField] TMP_Text resultHighScoreText;  // ハイスコア表示
    [SerializeField] TMP_Text resultDistanceText; // リザルト画面の距離表示
    [SerializeField] Button retryButton;      // リトライボタン
    [SerializeField] RankingManager rankingManager;
    [SerializeField] RankingView rankingView;

    public Button RetryButton => retryButton;
    public Button StartButton => startButton;

    public void ShowTitle(float highScore)
    {
        if (titlePanel == null || hudPanel == null || resultPanel == null || titleHighScoreText == null)
        {
            Debug.LogError("UIManager: タイトル画面に必要なUIが設定されていません。", this);
            return;
        }

        titlePanel.SetActive(true);
        hudPanel.SetActive(false);
        resultPanel.SetActive(false);
        titleHighScoreText.text = "Best " + (int)highScore + "m";
    }

    public void ShowHUD()
    {
        if (hudPanel == null || resultPanel == null || titlePanel == null)
        {
            Debug.LogError("UIManager: HUDに必要なUIが設定されていません。", this);
            return;
        }

        hudPanel.SetActive(true);
        resultPanel.SetActive(false);
        titlePanel.SetActive(false);
    }

    public void ShowResult(float distance, float highScore)
    {
        if (titlePanel == null || hudPanel == null || resultPanel == null || resultDistanceText == null || resultHighScoreText == null)
        {
            Debug.LogError("UIManager: リザルト画面に必要なUIが設定されていません。", this);
            return;
        }

        titlePanel.SetActive(false);
        hudPanel.SetActive(false);
        resultPanel.SetActive(true);
        resultDistanceText.text = (int)distance + "m";
        resultHighScoreText.text = "Best " + (int)highScore + "m";
        ShowRankingAsync(distance).Forget();
    }

    async UniTask ShowRankingAsync(float distance)
    {
        try
        {
            await rankingManager.SubmitScore(distance);
            await rankingView.Show();
        }
        catch (System.Exception e)
        {
            Debug.LogWarning(e);
        }
    
    }

    void Update()
    {
        if (distanceText != null)
        {
            distanceText.text = (int)GameManager.Distance + "m";
        }
    }
}