using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RockFall : MonoBehaviour
{
    [SerializeField] private GameObject go_gameOverZone;
    [SerializeField] private float xOffset;
    [SerializeField] private float leftSpeed;
    [SerializeField] private float fallSpeed;

    private Rigidbody2D rb;

    private Vector3 initPosition;
    public bool isFalling = false;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        initPosition = transform.position;

        rb.gravityScale = 0f;
    }


    public void Fall()
    {
        // tr_rock의 x축 위치가 최대 xOffset만큼 좌우로 랜덤하게 이동
        float randomOffset = Random.Range(-xOffset, xOffset);
        transform.position = new Vector3(transform.position.x + randomOffset, transform.position.y, transform.position.z);

        isFalling = true;
    }

    private void Reset()
    {
        isFalling = false;
        transform.position = initPosition;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.Equals(go_gameOverZone))
        {
            Reset();
        }
    }

    private void Update()
    {
        if (!isFalling) return;

        // 8시 방향(왼쪽-아래)으로 커스텀 중력 적용 이동
        Vector2 delta = new Vector2(-leftSpeed, -fallSpeed) * Time.deltaTime;
        rb.MovePosition(rb.position + delta);
    }

}
