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
    // フレーム時間をならした値（smoothDeltaTime）を1か所で計算し、全部の移動で共有する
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
        Time.timeScale = 1f; // ゲーム内の時間の流れる速さ。元に戻す
    }

    void Update()
    {
        // smoothDeltaTime：フレーム時間のバラつきをならした値
        Delta = Time.smoothDeltaTime;

        if (IsGameOver) return;
        if (!IsPlaying) return;

        // Speed + acceleration * Delta,かmaxSpeedの小さい方をSpeedにする
        Speed = Mathf.Min(Speed + acceleration * Delta, maxSpeed);
        // 速さ×時間＝このフレームで進んだ距離。毎フレーム足して合計距離（スコア）にする
        Distance += Speed * Delta;
    }

    public static void GameOver()
    {
        IsGameOver = true;
        IsPlaying = false;
        Debug.Log("Game Over  距離: " + (int)Distance + "m");
    }
}