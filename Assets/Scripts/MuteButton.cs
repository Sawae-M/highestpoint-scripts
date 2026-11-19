using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 押すたびに全部の音をオン/オフするボタン。設定は端末に保存する。
/// </summary>
public class MuteButton : MonoBehaviour
{
    [SerializeField] Button button;
    [SerializeField] Image icon;          // ボタンの Image
    [SerializeField] Sprite soundOnSprite;  // icon_sound
    [SerializeField] Sprite soundOffSprite; // icon_mute

    bool isMuted;

    void Start()
    {
        if (button == null)
        {
            Debug.LogError("MuteButton: buttonが設定されていません。", this);
            return;
        }

        if (icon == null)
        {
            Debug.LogError("MuteButton: iconが設定されていません。", this);
            return;
        }

        isMuted = PlayerPrefs.GetInt("Mute", 0) == 1; // 前回の設定を読む
        Apply();
        // ボタンが押されたら Toggle() を呼ぶ(On Clickと同じ)
        button.onClick.AddListener(Toggle);
    }

    void Toggle()
    {
        isMuted = !isMuted; // ! => 反対の状態にする
        // PlayerPrefs は boolをそのまま保存できないため、数値で保存する。1ならミュート、0なら音あり(ミュート化ミュートじゃないか)
        PlayerPrefs.SetInt("Mute", isMuted ? 1 : 0);
        PlayerPrefs.Save();
        Apply();
    }

    void Apply()
    {
        if (icon == null)
        {
            Debug.LogError("MuteButton: iconが設定されていません。", this);
            return;
        }

        // AudioListener.volume は全部の音の大きさ。0 が無音、1 が普通の音量
        // isMuted が true なら 0、false なら 1 にする
        // 条件 ? A : B 「条件が true なら A、false なら B」
        AudioListener.volume = isMuted ? 0f : 1f;
        //ミュートなら soundOffSprite（icon_mute）、そうでなければ soundOnSprite（icon_sound）にする
        icon.sprite = isMuted ? soundOffSprite : soundOnSprite;
    }
}