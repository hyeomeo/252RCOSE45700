using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SessionManager : MonoBehaviour
{
    // 싱글톤 사용
    private static SessionManager instance;
    public static SessionManager Instance => instance;

    private void Awake()
    {
        instance = this;
    }

    [SerializeField] private LevelBuilder levelBuilder;
    public GameObject panel_main;
    public GameObject panel_gameover;
    public GameObject[] runtimeObjects;
    public TextMeshProUGUI text_finalScore;

    private void Start()
    {
        ToggleRuntimeObjects(false);
        panel_gameover.SetActive(false);

        panel_main.SetActive(true);
    }

    public void StartGame()
    {
        panel_main.SetActive(false);

        ToggleRuntimeObjects(true);
    }

    public void GameOver()
    {
        Debug.Log("GAME OVER!");

        ToggleRuntimeObjects(false);
        text_finalScore.text = $"Your Score : {levelBuilder.score}";
        panel_gameover.SetActive(true);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(0);
    }

    private void ToggleRuntimeObjects(bool value)
    {
        foreach (var runtimeObject in runtimeObjects)
        {
            runtimeObject.SetActive(value);
        }
    }
}
