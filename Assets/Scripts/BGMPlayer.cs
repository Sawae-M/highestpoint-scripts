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
        // すでにBGMPlayerが存在する場合は自分を消す
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this; // 自分をinstanceにする(入れる)
        DontDestroyOnLoad(gameObject);
    }
}