using UnityEngine;
using TMPro;
/// <summary>
/// 画面の表示だけを担当する
/// 空のオブジェクト UIManager に付ける
/// </summary>
public class UIManager : MonoBehaviour
{
    [SerializeField] TMP_Text distanceText;   // プレイ中の距離表示

    void Update()
    {
        if (distanceText != null)
        {
            distanceText.text = (int)GameManager.Distance + "m";
        }
    }
}