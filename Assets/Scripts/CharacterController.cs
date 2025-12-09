using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterController : MonoBehaviour
{
    public bool isPlaying = false;

    private Rigidbody2D rb;
    private Animator animator;
    public float minJumpForce = 10f; // 최소 점프력
    public float maxJumpForce = 17f; // 최대 점프력
    public float chargeSpeed = 10f; // 차징 속도

    private float currentChargeTime = 0f;
    private bool isCharging = false;
    private bool isGrounded = true;
    private float initialX;

    private void Awake()
    {
        rb.simulated = false;
        SessionManager.Instance.OnStartGame += OnStartGame;
    }

    private void OnDisable()
    {
        SessionManager.Instance.OnStartGame -= OnStartGame;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        initialX = transform.position.x;
    }

    void Update()
    {
        if (!isPlaying) return;

        // 스페이스바를 누르고 있는 동안 차징
        if (Input.GetKey(KeyCode.Space) && isGrounded && !isCharging)
        {
            isCharging = true;
            currentChargeTime = 0f;
        }

        if (Input.GetKey(KeyCode.Space) && isCharging && isGrounded)
        {
            currentChargeTime += Time.deltaTime * chargeSpeed;
            currentChargeTime = Mathf.Min(currentChargeTime, 1f); // 최대 1로 제한
        }

        // 스페이스바를 뗄 때 점프
        if (Input.GetKeyUp(KeyCode.Space) && isCharging && isGrounded)
        {
            float jumpPower = Mathf.Lerp(minJumpForce, maxJumpForce, currentChargeTime);
            rb.velocity = new Vector2(rb.velocity.x, jumpPower);
            isGrounded = false;
            isCharging = false;
            currentChargeTime = 0f;
            animator.SetTrigger("JumpTrigger");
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
        }

        else if (collision.gameObject.CompareTag("Obstacle"))
        {
            SessionManager.Instance.GameOver();
        }
    }

    private void OnStartGame()
    {
        isPlaying = true;
        rb.simulated = true;
    }
}
