using UnityEngine;
/// <summary>
/// 背景をつないで出していくスクリプト
/// 空のオブジェクトに付ける
/// </summary>
public class BackgroundSpawner : MonoBehaviour
{
    [SerializeField] GameObject[] backgrounds;   // BG1, BG2, BG3 ...
    [SerializeField] Transform last;             // いちばん奥の背景
    [SerializeField] float length = 18f;         // 背景1個の長さ
    [SerializeField] float spawnZ = 72f;         // last がここより手前に来たら次を出す

    void LateUpdate()
    {
        if (last.position.z < spawnZ)
        {
            GameObject next = backgrounds[Random.Range(0, backgrounds.Length)];
            last = Instantiate(next, last.position + new Vector3(0, 0, length), Quaternion.identity).transform;
        }
    }
}