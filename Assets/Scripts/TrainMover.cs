using UnityEngine;

/// <summary>
/// 電車を前に進めるスクリプト
/// </summary>
public class TrainMover : MonoBehaviour

{
    [SerializeField] float destroyZ = -25f; // ここより手前に来たら消す
    /// <summary>
    /// プレイ中なら電車を手前に動かし、カメラの後ろまで来たら消す
    /// </summary>
    void Update()
    {
        if (!GameManager.IsPlaying) return;

        // 手前（z-方向）へ、速さ×時間のぶんだけ進める
        transform.position += Vector3.back * GameManager.Speed * GameManager.Delta;
        // 後ろに通り過ぎて見えなくなったら消す
        if (transform.position.z < destroyZ) Destroy(gameObject);
    }
}