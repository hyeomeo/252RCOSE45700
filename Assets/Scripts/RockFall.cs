using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RockFall : MonoBehaviour
{
    [SerializeField] private GameObject go_gameOverZone;
    [SerializeField] private float xOffset;
    [SerializeField] private float horizontalImpulse = 5f;

    private Rigidbody2D rb;

    private Vector3 initPosition;
    public bool isFalling = false;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        initPosition = transform.position;
        // 시작 시 물리 시뮬레이션 비활성화 (Fall에서 활성화)
        if (rb != null)
        {
            rb.simulated = false;
        }
    }


    public void Fall()
    {
        // tr_rock의 x축 위치가 최대 xOffset만큼 좌우로 랜덤하게 이동
        float randomOffset = Random.Range(-xOffset, xOffset);
        transform.position = new Vector3(transform.position.x + randomOffset, transform.position.y, transform.position.z);

        isFalling = true;
        rb.simulated = true;
        // 왼쪽으로 즉각적인 수평 킥 (중력은 Y로 작용)
        rb.AddForce(Vector2.left * horizontalImpulse, ForceMode2D.Impulse);
    }

    private void Reset()
    {
        isFalling = false;
        rb.simulated = false;
        transform.position = initPosition;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.Equals(go_gameOverZone))
        {
            Reset();
        }
    }

}
