using UnityEngine;
using TMPro;
using Cysharp.Threading.Tasks;

public class RankingView : MonoBehaviour
{
    [SerializeField] RankingManager rankingManager;
    [SerializeField] Transform list;
    [SerializeField] GameObject rowPrefab;

    public async UniTask Show()
    {
        gameObject.SetActive(true);
        foreach (Transform child in list) Destroy(child.gameObject);

        var entries = await rankingManager.GetTop10();
        foreach (var e in entries)
        {
            var texts = Instantiate(rowPrefab, list)
                .GetComponentsInChildren<TMP_Text>();
            texts[0].text = $"{e.Rank + 1}";
            texts[1].text = e.PlayerName.Split('#')[0];
            texts[2].text = $"{e.Score:F0}m";
        }
    }

    public void Hide() => gameObject.SetActive(false);
}