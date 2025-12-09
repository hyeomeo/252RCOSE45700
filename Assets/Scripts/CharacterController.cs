using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterController : MonoBehaviour
{
    public bool isPlaying = false;

    private Rigidbody2D rb;
    private Animator animator;
    public float minJumpForce = 10f; // 최소 점프력 (키다운 시 초기 점프력)
    public float maxJumpForce = 17f; // 최대 점프력 (홀드 시 도달 가능한 최대 상승 속도)
    public float chargeSpeed = 10f; // 홀드 중 추가 상승 속도(초당 가산)

    private bool isJumping = false; // 점프 중 추가 부스트 가능 상태
    private bool isGrounded = true;
    private float initialX;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        initialX = transform.position.x;
        rb.simulated = false;
    }

    void Update()
    {
        if (!isPlaying) return;

        // 스페이스바를 누를 때 즉시 점프 시작
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            isJumping = true;
            isGrounded = false;
            // 초기 점프력 적용
            rb.velocity = new Vector2(rb.velocity.x, minJumpForce);
            animator.SetTrigger("JumpTrigger");
        }

        // 누르고 있는 동안 추가 부스트(최대치까지)
        if (isJumping && Input.GetKey(KeyCode.Space))
        {
            float newVy = Mathf.Min(rb.velocity.y + chargeSpeed * Time.deltaTime, maxJumpForce);
            rb.velocity = new Vector2(rb.velocity.x, newVy);
        }

        // 키를 떼면 추가 부스트만 종료
        if (Input.GetKeyUp(KeyCode.Space))
        {
            isJumping = false;
        }

        // 상승이 멈췄다면 추가 부스트 종료
        if (isJumping && rb.velocity.y <= 0f)
        {
            isJumping = false;
        }

        // X 위치 고정
        if (transform.position.x != initialX)
        {
            transform.position = new Vector3(initialX, transform.position.y, transform.position.z);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // 땅에 닿으면 다시 점프 가능
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            isJumping = false;
        }

        else if (collision.gameObject.CompareTag("Obstacle"))
        {
            SessionManager.Instance.GameOver();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            SessionManager.Instance.GameOver();
        }
    }


    private void OnEnable()
    {
        isPlaying = true;
        rb.simulated = true;
    }
}
