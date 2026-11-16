using UnityEngine;
/// <summary>
/// レーンの移動
/// Root0〜Root6 のプレハブの親に付ける
/// </summary>
public class TrainMover : MonoBehaviour
{
    void Update()
    {
        if (!GameManager.IsPlaying) return;
        transform.position += Vector3.back * GameManager.Speed * Time.deltaTime;
        if (transform.position.z < -25f) Destroy(gameObject);
    }
}