using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 押すたびに全部の音をオン/オフするボタン。設定は端末に保存する。
/// </summary>
public class MuteButton : MonoBehaviour
{
    [SerializeField] Button button;
    [SerializeField] TMP_Text label;

    bool isMuted;

    void Start()
    {
        if (button == null)
        {
            Debug.LogError("MuteButton: buttonが設定されていません。", this);
            return;
        }

        if (label == null)
        {
            Debug.LogError("MuteButton: labelが設定されていません。", this);
            return;
        }

        isMuted = PlayerPrefs.GetInt("Mute", 0) == 1;   // 前回の設定を読む
        Apply();
        button.onClick.AddListener(Toggle);
    }

    void Toggle()
    {
        isMuted = !isMuted;
        PlayerPrefs.SetInt("Mute", isMuted ? 1 : 0);
        PlayerPrefs.Save();
        Apply();
    }

    void Apply()
    {
        if (label == null)
        {
            Debug.LogError("MuteButton: labelが設定されていません。", this);
            return;
        }

        AudioListener.volume = isMuted ? 0f : 1f;
        label.text = isMuted ? "×" : "♪";
    }
}