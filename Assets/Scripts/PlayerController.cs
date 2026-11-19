using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// プレイヤーの操作を受け付けるスクリプト
/// 移動、爆弾の使用、ゲームオーバー時の演出などを行う
/// </summary>
public class PlayerController : MonoBehaviour
{
    [SerializeField] InputActionReference tapAction;
    [SerializeField] InputActionReference pointAction;

    //左・真ん中・右の順に3レーン
    [SerializeField] Transform[] lanePoints;

    [SerializeField] Button bombButton; // HUD の爆弾ボタン
    bool hasBomb = true; // 爆弾を持っているかどうか(1回のみ)

    [Header("ゲームオーバー演出")]
    [SerializeField] float blastRadius = 6f;    // どのくらいの範囲の電車を飛ばすか
    [SerializeField] float blastForce = 12f;    // 飛ばす強さ
    [SerializeField] float blastUp = 1.5f;      // 上向きにどれだけ浮かせるか

    [Header("爆弾演出")]
    [SerializeField] float itemblastRadius = 6f;    // どのくらいの範囲の電車を飛ばすか
    [SerializeField] float itemblastForce = 12f;    // 飛ばす強さ
    [SerializeField] float itemblastUp = 1.5f;      // 上向きにどれだけ浮かせるか

    [Header("サウンド")]
    [SerializeField] AudioSource audioSource;   // PlayerのAudioSourceをドラッグ
    [SerializeField] AudioClip moveSound; //レーン移動時の効果音
    [SerializeField] AudioClip bombSound; //ゲームオーバー爆発時の効果音


    int lane = 1; //現在のレーン位置（0:左, 1:中央, 2:右）
    bool isReady;

    /// <summary>
    /// このスクリプト（オブジェクト）が有効になった瞬間に呼ばれる。(Awake のすぐ後、Start より前）
    /// OnEnable は有効になるたびに呼ばれる
    /// </summary>
    void OnEnable()
    {
        isReady = ValidateReferences();
        if (!isReady) return;

        // InputAction を有効にする。これをしないと入力を受け付けない
        tapAction.action.Enable();
        pointAction.action.Enable();
    }

    void Start()
    {
        bombButton.onClick.AddListener(UseBomb); // ボタンを押したら UseBomb
    }

    /// <summary>
    ///  Inspector に必要なものが入っているか
    /// </summary>
    /// <returns>全部入っていればtrue、足りなければfalse（エラーをConsoleに出す）</returns>
    bool ValidateReferences()
    {
        if (tapAction == null || tapAction.action == null)
        {
            Debug.LogError("PlayerController: tapActionが設定されていません。", this);
            return false;
        }

        if (pointAction == null || pointAction.action == null)
        {
            Debug.LogError("PlayerController: pointActionが設定されていません。", this);
            return false;
        }

        if (lanePoints == null || lanePoints.Length == 0)
        {
            Debug.LogError("PlayerController: lanePointsが設定されていません。", this);
            return false;
        }

        for (int i = 0; i < lanePoints.Length; i++)
        {
            if (lanePoints[i] == null)
            {
                Debug.LogError($"PlayerController: lanePoints[{i}]が設定されていません。", this);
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

        // タップ（クリック）入力で左右に移動する
        // このフレームでタップ（クリック）された瞬間だけ true になる
        if (tapAction.action.WasPressedThisFrame())
        {
            // UIのボタンを押したときは操作しない
            if (EventSystem.current.IsPointerOverGameObject()) return;

            // タップ（クリック）された位置。座標を入れる箱
            Vector2 pos;
            // タップを起こした機械（タッチ/マウス）に直接位置を聞く
            if (tapAction.action.activeControl?.device is Pointer pointer)
                pos = pointer.position.ReadValue();
            // 予備：Pointアクションから位置を読む
            else
                pos = pointAction.action.ReadValue<Vector2>();

            // Screen.width / 2f：画面の横幅の半分、真ん中より左なら - 1（左へ）、右なら 1（右へ）を MoveLane に渡す
            MoveLane(pos.x < Screen.width / 2f ? -1 : 1);
        }

        // キーボード（PC）：←→ または A/D
        var kb = Keyboard.current;
        // キーボードが接続されていれば
        if (kb != null)
        {
            if (kb.leftArrowKey.wasPressedThisFrame || kb.aKey.wasPressedThisFrame) MoveLane(-1);
            if (kb.rightArrowKey.wasPressedThisFrame || kb.dKey.wasPressedThisFrame) MoveLane(1);
            if (kb.spaceKey.wasPressedThisFrame) UseBomb();
        }
    }

    /// <summary>
    /// 左右にレーンを1つ移動する
    /// </summary>
    /// <param name="dir">-1で左、1で右</param>
    void MoveLane(int dir)
    {
        // 移動先のレーン番号を計算。ただし端からはみ出さないようにする
        int newLane = Mathf.Clamp(lane + dir, 0, lanePoints.Length - 1);
        if (newLane == lane) return;   // 端で動けないときは音も鳴らさない

        lane = newLane;
        transform.position = lanePoints[lane].position; // 瞬時にレーンの位置に移動

        if (moveSound) audioSource.PlayOneShot(moveSound); //移動音を再生
    }

    void OnTriggerEnter(Collider other)
    {
        if (GameManager.IsGameOver) return;

        // アイテムの爆弾を取ったときの処理
        if (other.CompareTag("Bomb"))
        {
            Debug.Log("爆弾取得");
            Bomb();
            Destroy(other.gameObject);
            return;
        }

        // 電車にぶつかったときの処理
        if (other.CompareTag("Train"))
        {
            Debug.Log("Game Over");
            GameManager.GameOver();
            Blast();
        }
    }

    /// <summary>
    /// 爆弾を使用済みにして、ボタンを押せなくする
    /// </summary>
    void UseBomb()
    {
        if (!hasBomb) return;
        if (GameManager.IsGameOver || !GameManager.IsPlaying) return;

        hasBomb = false;
        bombButton.interactable = false;   // 使ったらボタンを押せなくする（灰色になる）
        Bomb();
    }

    /// <summary>
    /// ゲームオーバー時の爆発演出。プレイヤー周辺の Train を吹き飛ばす
    /// </summary>
    void Blast()
    {
        // プレイヤーを中心に半径blastRadiusの球を作り、その中にあるコライダーを全部集める
        Collider[] hits = Physics.OverlapSphere(transform.position, blastRadius);
        if (bombSound) audioSource.PlayOneShot(bombSound); // 爆発音を再生

        foreach (Collider hit in hits)
        {
            if (!hit.CompareTag("Train")) continue;

            // コライダーが属するRigidbodyを取得
            Rigidbody rb = hit.attachedRigidbody;
            if (rb == null) continue;

            rb.isKinematic = false;     // 物理で動くようにする
            rb.useGravity = true;       // 落ちてくるようにする
            // プレイヤーの位置から外向き＋上向きに、一瞬でドンと飛ばす力を加える
            rb.AddExplosionForce(blastForce, transform.position, blastRadius, blastUp, ForceMode.Impulse);
            rb.AddTorque(Random.insideUnitSphere * blastForce, ForceMode.Impulse);   // くるくる回す
        }
    }

    /// <summary>
    /// アイテムの爆弾。周りの電車を吹き飛ばし、タグを外して当たらないようにする
    /// </summary>
    void Bomb()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, itemblastRadius); // プレイヤー周辺の爆発範囲内のコライダーを取得
        if (bombSound) audioSource.PlayOneShot(bombSound); // 爆発音を再生

        foreach (Collider hit in hits)
        {
            if (!hit.CompareTag("Train")) continue;

            Rigidbody rb = hit.attachedRigidbody;
            if (rb == null) continue;

            hit.tag = "Untagged"; //タグを外してGameOverの判定を無くす

            // Blast()と同じ処理
            rb.isKinematic = false;
            rb.useGravity = true;
            rb.AddExplosionForce(itemblastForce, transform.position, itemblastRadius, itemblastUp, ForceMode.Impulse);
            rb.AddTorque(Random.insideUnitSphere * itemblastForce, ForceMode.Impulse);
        }
    }
}
