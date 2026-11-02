using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControll : MonoBehaviour
{
    [SerializeField] float moveSpeed = 15f;

    [SerializeField] InputActionReference tapAction;
    [SerializeField] InputActionReference pointAction;

    //左・真ん中・右の順に3レーン
    [SerializeField] Transform[] lanePoints;

    int lane = 1; //現在のレーン位置（0:左, 1:中央, 2:右）

    void OnEnable()
    {
        tapAction.action.Enable();
        pointAction.action.Enable();
    }

    void Update()
    {
        //if (GameManager.IsGameOver) return;

        if (tapAction.action.WasPressedThisFrame())
        {
            Vector2 pos = pointAction.action.ReadValue<Vector2>();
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
        if (other.CompareTag("Train"))
        {
            Debug.Log("Game Over");
            //GameManager.GameOver();
        }
    }
}
