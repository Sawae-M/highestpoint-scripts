using UnityEngine;
using TMPro;
using UnityEngine.UI;
/// <summary>
/// 画面の表示だけを担当する
/// 空のオブジェクト UIManager に付ける
/// </summary>
public class UIManager : MonoBehaviour
{
    [SerializeField] GameObject hudPanel; // プレイ中のUI
    [SerializeField] GameObject resultPanel; // リザルト画面のUI
    [SerializeField] TMP_Text distanceText;   // プレイ中の距離表示
    [SerializeField] TMP_Text resultHighScoreText;  // ハイスコア表示
    [SerializeField] TMP_Text resultDistanceText; // リザルト画面の距離表示
    [SerializeField] Button retryButton;      // リトライボタン

    public Button RetryButton => retryButton;

    public void ShowHUD()
    {
        hudPanel.SetActive(true);
        resultPanel.SetActive(false);
    }

    public void ShowResult(float distance, float highScore)
    {
        hudPanel.SetActive(false);
        resultPanel.SetActive(true);
        resultDistanceText.text = (int)distance + "m";
        resultHighScoreText.text = "Best" + (int)highScore + "m";
    }

    void Update()
    {
        if (distanceText != null)
        {
            distanceText.text = (int)GameManager.Distance + "m";
        }
    }
}