using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// プレイヤーの入力を受け取り、タップした方向に応じて移動するレーンを切り替えるスクリプト。
/// ゲームプレイ中のみ入力を受け付け、左端・中央・右端の3レーン内でプレイヤーを移動させる。
/// </summary>
public class PlayerControll : MonoBehaviour
{
    [SerializeField] InputActionReference tapAction;
    [SerializeField] InputActionReference pointAction;
    //[SerializeField] float moveSpeed = 5f;

    //左・真ん中・右の順に3レーン
    [SerializeField] Transform[] lanePoints;

    [Header("ゲームオーバー演出")]
    [SerializeField] float blastRadius = 6f;    // どのくらいの範囲の電車を飛ばすか
    [SerializeField] float blastForce = 12f;    // 飛ばす強さ
    [SerializeField] float blastUp = 1.5f;      // 上向きにどれだけ浮かせるか

    int lane = 1; //現在のレーン位置（0:左, 1:中央, 2:右）
    bool isReady;

    void OnEnable()
    {
        isReady = ValidateReferences();
        if (!isReady) return;

        tapAction.action.Enable();
        pointAction.action.Enable();
    }

    bool ValidateReferences()
    {
        if (tapAction == null || tapAction.action == null)
        {
            Debug.LogError("PlayerControll: tapActionが設定されていません。", this);
            return false;
        }

        if (pointAction == null || pointAction.action == null)
        {
            Debug.LogError("PlayerControll: pointActionが設定されていません。", this);
            return false;
        }

        if (lanePoints == null || lanePoints.Length == 0)
        {
            Debug.LogError("PlayerControll: lanePointsが設定されていません。", this);
            return false;
        }

        for (int i = 0; i < lanePoints.Length; i++)
        {
            if (lanePoints[i] == null)
            {
                Debug.LogError($"PlayerControll: lanePoints[{i}]が設定されていません。", this);
                return false;
            }
        }

        return true;
    }

    void Update()
    {
        if (!isReady) return;
        if (GameManager.IsGameOver) return;
        if (!GameManager.IsPlaying) return;

        if (tapAction.action.WasPressedThisFrame())
        {
            Vector2 pos;
            if (tapAction.action.activeControl?.device is Pointer pointer)
                pos = pointer.position.ReadValue();
            else
                pos = pointAction.action.ReadValue<Vector2>();

            MoveLane(pos.x < Screen.width / 2f ? -1 : 1);
        }
    }

    void MoveLane(int dir)
    {
        lane = Mathf.Clamp(lane + dir, 0, lanePoints.Length - 1);
        transform.position = lanePoints[lane].position; // 瞬時にレーンの位置に移動
    }

    void OnTriggerEnter(Collider other)
    {
        if (GameManager.IsGameOver) return;     // 2回目以降は無視（飛んできた電車にまた当たるため）
        if (!other.CompareTag("Train")) return;

        Debug.Log("Game Over");
        GameManager.GameOver();
        Blast();
    }

    void Blast()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, blastRadius);

        foreach (Collider hit in hits)
        {
            if (!hit.CompareTag("Train")) continue;

            Rigidbody rb = hit.attachedRigidbody;
            if (rb == null) continue;

            rb.isKinematic = false;     // 物理で動くようにする
            rb.useGravity = true;       // 落ちてくるようにする
            rb.AddExplosionForce(blastForce, transform.position, blastRadius, blastUp, ForceMode.Impulse);
            rb.AddTorque(Random.insideUnitSphere * blastForce, ForceMode.Impulse);   // くるくる回す
        }
    }
}
