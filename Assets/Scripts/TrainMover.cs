using UnityEngine;

public class TrainMover : MonoBehaviour

{
    [SerializeField] float destroyZ = -25f;   // ここより手前に来たら消す

    void Update()
    {
        if (!GameManager.IsPlaying) return;
        transform.position += Vector3.back * GameManager.Speed * Time.deltaTime;
        if (transform.position.z < destroyZ) Destroy(gameObject);
    }
}