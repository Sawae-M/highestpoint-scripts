using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.EventSystems;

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

    [SerializeField] Button bombButton;   // HUD の爆弾ボタン
    bool hasBomb = true;

    [Header("ゲームオーバー演出")]
    [SerializeField] float blastRadius = 6f;    // どのくらいの範囲の電車を飛ばすか
    [SerializeField] float blastForce = 12f;    // 飛ばす強さ
    [SerializeField] float blastUp = 1.5f;      // 上向きにどれだけ浮かせるか

    [Header("爆弾演出")]
    [SerializeField] float ItemblastRadius = 6f;    // どのくらいの範囲の電車を飛ばすか
    [SerializeField] float ItemblastForce = 12f;    // 飛ばす強さ
    [SerializeField] float ItemblastUp = 1.5f;      // 上向きにどれだけ浮かせるか

    [Header("サウンド")]
    [SerializeField] AudioSource audioSource;   // PlayerのAudioSourceをドラッグ
    [SerializeField] AudioClip moveSound; //レーン移動時の効果音
    [SerializeField] AudioClip bombSound; //ゲームオーバー爆発時の効果音


    int lane = 1; //現在のレーン位置（0:左, 1:中央, 2:右）
    bool isReady;

    void OnEnable()
    {
        isReady = ValidateReferences();
        if (!isReady) return;

        tapAction.action.Enable();
        pointAction.action.Enable();
    }

    void Start()
    {
        bombButton.onClick.AddListener(UseBomb);   // ボタンを押したら UseBomb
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
            if (EventSystem.current.IsPointerOverGameObject()) return;

            Vector2 pos;
            if (tapAction.action.activeControl?.device is Pointer pointer)
                pos = pointer.position.ReadValue();
            else
                pos = pointAction.action.ReadValue<Vector2>();

            MoveLane(pos.x < Screen.width / 2f ? -1 : 1);
        }

        // キーボード（PC）：←→ または A/D
        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.leftArrowKey.wasPressedThisFrame || kb.aKey.wasPressedThisFrame) MoveLane(-1);
            if (kb.rightArrowKey.wasPressedThisFrame || kb.dKey.wasPressedThisFrame) MoveLane(1);
            if (kb.spaceKey.wasPressedThisFrame) UseBomb();
        }
    }

    void MoveLane(int dir)
    {
        int newLane = Mathf.Clamp(lane + dir, 0, lanePoints.Length - 1);
        if (newLane == lane) return;   // 端で動けないときは音も鳴らさない

        lane = newLane;
        transform.position = lanePoints[lane].position; // 瞬時にレーンの位置に移動

        if (moveSound) audioSource.PlayOneShot(moveSound); //移動音を再生
    }

    void OnTriggerEnter(Collider other)
    {
        if (GameManager.IsGameOver) return;

        if (other.CompareTag("Bomb"))
        {
            Debug.Log("爆弾取得");
            Bomb();
            Destroy(other.gameObject);
            return;
        }

        if (other.CompareTag("Train"))
        {
            Debug.Log("Game Over");
            GameManager.GameOver();
            Blast();
        }
    }

    void UseBomb()
    {
        if (!hasBomb) return;
        if (GameManager.IsGameOver || !GameManager.IsPlaying) return;

        hasBomb = false;
        bombButton.interactable = false;   // 使ったらボタンを押せなくする（灰色になる）
        Bomb();
    }

    void Blast()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, blastRadius);
        if (bombSound) audioSource.PlayOneShot(bombSound); // 爆発音を再生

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
    void Bomb()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, ItemblastRadius); // プレイヤー周辺の爆発範囲内のコライダーを取得
        if (bombSound) audioSource.PlayOneShot(bombSound); // 爆発音を再生

        foreach (Collider hit in hits)
        {
            if (!hit.CompareTag("Train")) continue;

            Rigidbody rb = hit.attachedRigidbody;
            if (rb == null) continue;

            hit.tag = "Untagged"; //タグを外してGameOverの判定を無くす

            rb.isKinematic = false;     // 物理で動くようにする
            rb.useGravity = true;       // 落ちてくるようにする
            rb.AddExplosionForce(ItemblastForce, transform.position, ItemblastRadius, ItemblastUp, ForceMode.Impulse);
            rb.AddTorque(Random.insideUnitSphere * ItemblastForce, ForceMode.Impulse);   // くるくる回す
        }
    }
}
