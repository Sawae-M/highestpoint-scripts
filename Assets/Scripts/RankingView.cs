using UnityEngine;
using TMPro;
using Cysharp.Threading.Tasks;

/// <summary>
/// ランキングを作成するビュー。ScrollView の Content にアタッチする。
/// Hierarchy の並び順で、[0] 順位、[1] 名前、[2] スコアの順に入る
/// </summary>
public class RankingView : MonoBehaviour
{
    [SerializeField] RankingManager rankingManager; // RankingManager をドラッグして設定する
    [SerializeField] Transform list; // ランキングの行を並べる親オブジェクト。ScrollView の Content を設定する
    [SerializeField] GameObject rowPrefab; // ランキングの行のプレハブ。TextMeshProUGUI を3つ並べたものを作ってPrefabにしたものを入れる

    /// <summary>
    /// ランキングを表示する：前の行を消して、上位10人を1行ずつ作って並べる
    /// Vertical Layout Group が自動で縦に並べてくれる
    /// </summary>
    /// <returns></returns>
    public async UniTask Show()
    {
        gameObject.SetActive(true);
        // 前に表示した行を全部消す（重なって増えないように）
        foreach (Transform child in list) Destroy(child.gameObject);

        // サーバーから上位10人を取得（通信なので待つ）
        var entries = await rankingManager.GetTop10();
        // e = ランキング1人分のデータ（Rank:順位, PlayerName:名前, Score:スコア）
        foreach (var e in entries)
        {
            // 行プレハブを作り、中の文字（[0]順位 [1]名前 [2]スコア）を取得
            var texts = Instantiate(rowPrefab, list)
                .GetComponentsInChildren<TMP_Text>();
            texts[0].text = $"{e.Rank + 1}"; // Rankは0始まりなので+1
            texts[1].text = e.PlayerName.Split('#')[0]; // 自動で付く「#1234」を外す
            texts[2].text = $"{e.Score:F0}m"; // 小数なしで表示
        }
    }
}