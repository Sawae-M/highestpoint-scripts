using UnityEngine;

/// <summary>
/// シーンを読み直してもBGMを止めずに鳴らし続ける。
/// DontDestroyOnLoadを使ってシーンをまたいで生き続ける。
/// </summary>
public class BGMPlayer : MonoBehaviour
{
    static BGMPlayer instance;

    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }
}