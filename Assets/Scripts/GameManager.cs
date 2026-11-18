using UnityEngine;

/// <summary>
/// ゲーム中の速度や進行距離、プレイ状態を管理するスクリプト。
/// プレイ中は時間の経過に合わせて速度と距離を更新し、ゲームオーバー時にゲームを停止する。
/// </summary>
public class GameManager : MonoBehaviour
{
    public static float Speed;        // 今の流れる速さ（m/秒）
    public static float Distance;     // 進んだ距離（スコア）
    public static bool IsGameOver;
    public static bool IsPlaying;
    public static float Delta;

    [SerializeField] float startSpeed = 10f;   // 最初の速さ
    [SerializeField] float acceleration = 0.2f; // 1秒ごとに増える速さ
    [SerializeField] float maxSpeed = 40f;     // 速さの上限

    void Start()
    {
        IsPlaying = false;
        Speed = startSpeed;
        Distance = 0f;
        IsGameOver = false;
        Time.timeScale = 1f;   // リスタート時に止まったままにならないように
    }

    void Update()
    {
        Delta = Time.smoothDeltaTime;

        if (IsGameOver) return;
        if (!IsPlaying) return;

        Speed = Mathf.Min(Speed + acceleration * Delta, maxSpeed);
        Distance += Speed * Delta;
    }

    public static void GameOver()
    {
        IsGameOver = true;
        IsPlaying = false;
        Debug.Log("Game Over  距離: " + (int)Distance + "m");
    }
}