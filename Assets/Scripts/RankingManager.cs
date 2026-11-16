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

    public async UniTask SetName()
    {
        string name = nameInput.text.Trim();
        if (string.IsNullOrEmpty(name)) name = "Player";
        name = name.Replace(" ", ""); // 空白は使えない

        PlayerPrefs.SetString("PlayerName", name);
        await AuthenticationService.Instance.UpdatePlayerNameAsync(name);
    }
    async void Start()
    {
        await UnityServices.InitializeAsync();
        if (!AuthenticationService.Instance.IsSignedIn)
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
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
