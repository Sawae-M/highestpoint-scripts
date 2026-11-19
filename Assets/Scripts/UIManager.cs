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
    [SerializeField] TMP_Text distanceText; // プレイ中の距離表示
    [SerializeField] TMP_Text resultHighScoreText; // ハイスコア表示
    [SerializeField] TMP_Text resultDistanceText; // リザルト画面の距離表示
    [SerializeField] Button retryButton; // リトライボタン
    [SerializeField] RankingManager rankingManager; // ランキング管理スクリプト
    [SerializeField] RankingView rankingView; // ランキング表示スクリプト

    public Button RetryButton => retryButton; // リトライボタンへのアクセスを提供するプロパティ
    public Button StartButton => startButton; // スタートボタンへのアクセスを提供するプロパティ

    /// <summary>
    /// タイトル画面だけを表示し、ハイスコアを書く
    /// </summary>
    /// <param name="highScore"></param>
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

    /// <summary>
    /// プレイ中の画面（HUD：距離・爆弾ボタン）だけを表示する
    /// </summary>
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
    
    /// <summary>
    /// リザルト画面を表示する
    /// </summary>
    /// <param name="distance"></param>
    /// <param name="highScore"></param>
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
        // スコア送信とランキング表示は通信で時間がかかるので、待たずに裏で進める（Forget）
        ShowRankingAsync(distance).Forget();
    }

    /// <summary>
    /// 今回のスコアを世界ランキングに送って、そのあと上位を表示する
    /// 失敗してもゲームは止めない
    /// </summary>
    /// <param name="distance"></param>
    /// <returns></returns>
    async UniTask ShowRankingAsync(float distance)
    {
        try
        {
            //// 今回の距離を送信 → 送り終わってから上位10人を表示（自分のスコアも反映される）
            await rankingManager.SubmitScore(distance);
            await rankingView.Show();
        }
        // 失敗したら警告を出すだけにして、ゲームは止めない
        catch (System.Exception e)
        {
            Debug.LogWarning(e);
        }
    }

    /// <summary>
    /// プレイ中の距離表示を、毎フレーム今の距離に書きかえる
    /// </summary>
    void Update()
    {
        if (distanceText != null)
        {
            distanceText.text = (int)GameManager.Distance + "m";
        }
    }
}