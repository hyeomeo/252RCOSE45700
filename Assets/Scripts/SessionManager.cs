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
    [SerializeField] private BackgroundScroll backgroundScroll;
    public GameObject panel_main;
    public GameObject panel_gameover;
    public GameObject[] runtimeObjects;
    public TextMeshProUGUI text_finalScore;
    public TextMeshProUGUI[] text_scoreRecords;

    private void Start()
    {
        // 기록 데이터 설정
        LoadRecord();

        // 오브젝트 활성화 설정
        backgroundScroll.hasStarted = false;

        ToggleRuntimeObjects(false);
        panel_gameover.SetActive(false);

        panel_main.SetActive(true);
    }

    public void StartGame()
    {
        panel_main.SetActive(false);
        backgroundScroll.hasStarted = true;
        ToggleRuntimeObjects(true);
    }

    public void GameOver()
    {
        Debug.Log("GAME OVER!");

        ToggleRuntimeObjects(false);

        int score = levelBuilder.score;
        text_finalScore.text = $"Your Score : {score}";
        panel_gameover.SetActive(true);

        SaveRecord(score);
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

    private void LoadRecord()
    {
        if (!PlayerPrefs.HasKey("score_first"))
            PlayerPrefs.SetInt("score_first", 0);
        else
            text_scoreRecords[0].text = $"1st Score : {PlayerPrefs.GetInt("score_first")}";

        if (!PlayerPrefs.HasKey("score_second"))
            PlayerPrefs.SetInt("score_second", 0);
        else
            text_scoreRecords[1].text = $"2nd Score : {PlayerPrefs.GetInt("score_second")}";

        if (!PlayerPrefs.HasKey("score_third"))
            PlayerPrefs.SetInt("score_third", 0);
        else
            text_scoreRecords[2].text = $"3rd Score : {PlayerPrefs.GetInt("score_third")}";

        PlayerPrefs.Save();
    }

    private void SaveRecord(int score)
    {
        // 기록을 저장하고 기존 기록 재정렬하기
        int first = PlayerPrefs.GetInt("score_first", 0);
        int second = PlayerPrefs.GetInt("score_second", 0);
        int third = PlayerPrefs.GetInt("score_third", 0);

        List<int> scores = new List<int> { first, second, third, score };
        scores.Sort((a, b) => b.CompareTo(a)); // 내림차순 정렬

        PlayerPrefs.SetInt("score_first", scores.Count > 0 ? scores[0] : 0);
        PlayerPrefs.SetInt("score_second", scores.Count > 1 ? scores[1] : 0);
        PlayerPrefs.SetInt("score_third", scores.Count > 2 ? scores[2] : 0);
        PlayerPrefs.Save();
    }
}
