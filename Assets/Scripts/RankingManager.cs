using UnityEngine;
using TMPro;
using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using Unity.Services.Leaderboards.Models;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.Leaderboards;

/// <summary>
/// ランキングを管理するマネージャー
/// PlayerPrefs に保存された名前を使って、Unity Services の Leaderboards にスコアを送信したり、上位10人のランキングを取得する
/// </summary>
public class RankingManager : MonoBehaviour
{
    [SerializeField] TMP_InputField nameInput; // 名前を入力する InputField をドラッグして設定する

    const string BoardId = "distance";
    const string DefaultName = "Player";

    /// <summary>
    /// 入力された名前を整えて、端末に保存し、ランキング用の名前としてサーバーに登録する
    /// </summary>
    public async UniTask SetName()
    {
        // 前後の空白を取る
        string name = nameInput.text.Trim();
        // 空なら "Player" にする
        if (string.IsNullOrEmpty(name)) name = DefaultName;
        name = name.Replace(" ", ""); // 空白は使えない（途中のスペースも消す）

        // PlayerPrefs に保存する。次回起動時に自動で読み込むため
        PlayerPrefs.SetString("PlayerName", name);
        PlayerPrefs.Save();
        // サーバーに名前を登録
        await AuthenticationService.Instance.UpdatePlayerNameAsync(name);
    }

    // ボタンのOn Click用の入り口。On ClickはUniTaskの関数を登録できないので、voidで包んでForget（待たずに実行）する
    // （消すとボタンが効かなくなる）
    public void OnClickSetName() => SetName().Forget();

    /// <summary>
    /// 前回の名前を入力欄に戻す → ランキングのサービスにログインする → 名前を登録する
    /// </summary>
    async void Start()
    {
        // 前回保存した名前を入力欄に戻す（自動で付けた"Player"のときは空のままにする）
        string saved = PlayerPrefs.GetString("PlayerName", "");
        if (!string.IsNullOrEmpty(saved) && saved != DefaultName)
        {
            nameInput.text = saved;
        }

        // Unity Gaming Servicesを使う準備（最初に必ず呼ぶ）
        await UnityServices.InitializeAsync();
        // ログインしていなければ、匿名ログイン（ランキングに送るのに必要）
        if (!AuthenticationService.Instance.IsSignedIn)
            await AuthenticationService.Instance.SignInAnonymouslyAsync();

        // 名前をサーバーに登録（未入力なら"Player"）
        string name = string.IsNullOrEmpty(saved) ? DefaultName : saved;
        await AuthenticationService.Instance.UpdatePlayerNameAsync(name);
    }

    /// <summary>
    /// 今回の距離を、世界ランキングに送る
    /// Best score設定なので自己ベストを超えたときだけ更新される
    /// </summary>
    /// <param name="distance"></param>
    public async UniTask SubmitScore(float distance)
    {
        await LeaderboardsService.Instance.AddPlayerScoreAsync(BoardId, distance);
    }

    /// <summary>
    /// 世界ランキングの上位10人を取得する（通信が終わったら1人分データのリストを返す）
    /// </summary>
    /// <returns></returns>
    public async UniTask<List<LeaderboardEntry>> GetTop10()
    {
        // "distance"ランキングから上位10人まで取得
        var res = await LeaderboardsService.Instance.GetScoresAsync(BoardId, new GetScoresOptions { Limit = 10 });
        // 返事の中の10人分のリストだけを返す
        return res.Results;
    }
}
