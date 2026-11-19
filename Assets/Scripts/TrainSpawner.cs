using UnityEngine;
/// <summary>
/// 初期配置終了後、電車を生成するスクリプト
/// 空のオブジェクトに付ける
/// いちばん奥の電車パターンが近づいてきたら、そのさらに奥に次のパターンをつなげて出す
/// </summary>
public class TrainSpawner : MonoBehaviour
{
    [SerializeField] GameObject[] patterns;   // 電車の配置パターンのプレハブを入れる
    [SerializeField] Transform last;          // いちばん奥のパターン

    void LateUpdate()
    {
        if (last.position.z < 72f)
        {
            // ランダムに次のパターンを選ぶ
            GameObject next = patterns[Random.Range(0, patterns.Length)];
            // いちばん奥のパターンのさらに奥に次のパターンを出す
            // Quaternion.identity：回転なし
            last = Instantiate(next, last.position + new Vector3(0, 0, 18f), Quaternion.identity).transform;
        }
    }
}
