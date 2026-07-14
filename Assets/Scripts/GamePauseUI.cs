using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class GamePauseUI : MonoBehaviour
{
    [SerializeField] private GameObject gamePausePanel;
    [SerializeField] private GameObject blackBG;



    private void Start()
    {
        gamePausePanel.SetActive(false);
        blackBG.SetActive(false);
    }
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        gamePausePanel.SetActive(false);
        blackBG.SetActive(false);
        Debug.Log(GameManager.isGamePaused);
    }
    public void GoToHome()
    {
        SceneManager.LoadScene("MainMenu");
    }
    public void CancleGame()
    {
        gamePausePanel.SetActive(false);
        blackBG.SetActive(false);
        GameManager.GamePause(false);
        FindObjectOfType<FruitPreview>().IgnoreNextRelease();
    }
    public void SettingGame()
    {
        gamePausePanel.SetActive(true);
        blackBG.SetActive(true);
        GameManager.GamePause(true);
    }
}
