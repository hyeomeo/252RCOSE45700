using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RockFall : MonoBehaviour
{
    [SerializeField] private Transform tr_rock;
    [SerializeField] private GameObject go_gameOverZone;
    [SerializeField] private float xOffset;

    private Rigidbody2D rb;

    private Vector3 initPosition;
    public bool isFalling = false;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        initPosition = tr_rock.transform.position;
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
        tr_rock.position = new Vector3(tr_rock.position.x + randomOffset, tr_rock.position.y, tr_rock.position.z);

        isFalling = true;
        rb.simulated = true;
        rb.AddForce(Vector2.left);
    }

    private void Reset()
    {
        isFalling = false;
        rb.simulated = false;
        tr_rock.transform.position = initPosition;

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.Equals(go_gameOverZone))
        {
            Reset();
        }
    }

}
