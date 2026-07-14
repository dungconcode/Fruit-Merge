using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject blackBG;
    [SerializeField] private Text scoreText;

    AudioManager audioManager;

    private void Awake()
    {
        audioManager = GameObject.FindWithTag("Audio").GetComponent<AudioManager>();
    }
    private void Start()
    {
        gameOverPanel.SetActive(false);
        blackBG.SetActive(false);
    }
    private void OnEnable()
    {
        GameManager.OnGameOver += GameOverEnale;
    }
    private void OnDisable()
    {
        GameManager.OnGameOver -= GameOverEnale;
    }
    private void GameOverEnale()
    {
        audioManager.PlaySFX(audioManager.gameOver);
        blackBG.SetActive(true);
        gameOverPanel.SetActive(true);
        StartCoroutine(CountScore(ScoreManager.Instance.Score));
    }

    private IEnumerator CountScore(int targetScore)
    {
        int currentScore = 0;
        float deltaTime = 1.5f;
        float elapsedTime = 0f;
        while(elapsedTime < deltaTime)
        {
            elapsedTime += Time.deltaTime;
            currentScore = Mathf.RoundToInt(Mathf.Lerp(0, targetScore, elapsedTime / deltaTime));
            scoreText.text = currentScore.ToString();
            yield return null;
        }
        scoreText.text = targetScore.ToString();
    }    
    public void GoToHome()
    {
        SceneManager.LoadScene("MainMenu");
    }  
}
