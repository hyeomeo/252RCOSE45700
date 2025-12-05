using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundScroll : MonoBehaviour
{
    [SerializeField] private Transform background_1;
    [SerializeField] private Transform background_2;
    public float scrollOffset; // 배경 이미지의 너비
    public float scrollSpeed;
    public bool hasStarted;

    private float scrollBuffer;


    void Update()
    {
        if (hasStarted)
        {

            // 두 배경을 왼쪽으로 이동
            background_1.Translate(Vector3.left * scrollSpeed * Time.deltaTime);
            background_2.Translate(Vector3.left * scrollSpeed * Time.deltaTime);
            scrollBuffer += scrollSpeed * Time.deltaTime;


            if (scrollBuffer >= scrollOffset * 2)
            {
                background_2.position = new Vector3(background_1.position.x + scrollOffset, background_2.position.y, background_2.position.z);
                scrollBuffer = 0;
            }
            else if (scrollBuffer >= scrollOffset)
            {
                background_1.position = new Vector3(background_2.position.x + scrollOffset, background_1.position.y, background_1.position.z);
            }

        }
    }

    public void StartScrolling()
    {
        hasStarted = true;
    }
}
