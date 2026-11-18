using UnityEngine;
using TMPro;
using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using Unity.Services.Leaderboards.Models;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.Leaderboards;

public class RankingManager : MonoBehaviour
{
    [SerializeField] TMP_InputField nameInput;

    const string BoardId = "distance";
    const string DefaultName = "Player";

    public async UniTask SetName()
    {

        string name = nameInput.text.Trim();
        if (string.IsNullOrEmpty(name)) name = DefaultName;
        name = name.Replace(" ", ""); // 空白は使えない

        PlayerPrefs.SetString("PlayerName", name);
        PlayerPrefs.Save();
        await AuthenticationService.Instance.UpdatePlayerNameAsync(name);

    }

    public void OnClickSetName() => SetName().Forget();

    async void Start()
    {
        string saved = PlayerPrefs.GetString("PlayerName", "");
        if (!string.IsNullOrEmpty(saved) && saved != DefaultName)
        {
            nameInput.text = saved;
        }

        await UnityServices.InitializeAsync();
        if (!AuthenticationService.Instance.IsSignedIn)
            await AuthenticationService.Instance.SignInAnonymouslyAsync();

        string name = string.IsNullOrEmpty(saved) ? DefaultName : saved;
        await AuthenticationService.Instance.UpdatePlayerNameAsync(name);
    }

    public async UniTask SubmitScore(float distance)
    {
        await LeaderboardsService.Instance.AddPlayerScoreAsync(BoardId, distance);
    }

    public async UniTask<List<LeaderboardEntry>> GetTop10()
    {
        var res = await LeaderboardsService.Instance.GetScoresAsync(BoardId, new GetScoresOptions { Limit = 10 });
        return res.Results;
    }   
}
