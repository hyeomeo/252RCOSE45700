using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SessionManager : MonoBehaviour
{
    // 싱글톤 사용
    private static SessionManager instance;
    public static SessionManager Instance => instance;

    private void Awake()
    {
        instance = this;
    }

    public Action OnStartGame;
    public GameObject panel_gameover;
    public GameObject[] runtimeObjects;

    private void Start()
    {
        foreach (var runtimeObject in runtimeObjects)
        {
            runtimeObject.SetActive(false);
        }
    }

    public void StartGame()
    {
        foreach (var runtimeObject in runtimeObjects)
        {
            runtimeObject.SetActive(true);
        }

        OnStartGame.Invoke();
    }

    public void GameOver()
    {
        Debug.Log("GAME OVER!");
        panel_gameover.SetActive(true);
    }
}
