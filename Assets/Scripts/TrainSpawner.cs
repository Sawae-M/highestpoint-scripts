using UnityEngine;
/// <summary>
/// 初期配置終了後、電車を生成するスクリプト
/// 空のオブジェクトに付ける
/// </summary>
public class TrainSpawner : MonoBehaviour
{
    [SerializeField] GameObject[] patterns;   // Root1~Root6
    [SerializeField] Transform last;          // いちばん奥のパターン

    void LateUpdate()
    {
        if (last.position.z < 72f)
        {
            GameObject next = patterns[Random.Range(0, patterns.Length)];
            last = Instantiate(next, last.position + new Vector3(0, 0, 18f), Quaternion.identity).transform;
        }
    }
}
