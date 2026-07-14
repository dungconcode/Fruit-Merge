using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;   

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;
    int score = 0;
    int tmpScore = 0;
    int highScore = 0;
    [SerializeField] Text scoreText;
    [SerializeField] Text highScoreText;
    [SerializeField] GameObject bonusBG;
    [SerializeField] GameObject blackBG;
    [SerializeField] GameObject goldBG;
    [SerializeField] private Text priceText;

    private bool isShowingBonus = false;

    private Vector3 sizeTarget = new Vector3(1, 1, 1);
    public int Score { get { return score; } }

    private void Start()
    {
        Instance = this;
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        UpdateUI();
        bonusBG.SetActive(false);
        bonusBG.transform.localScale = Vector3.zero;
        blackBG.SetActive(false);
        goldBG.SetActive(false);
    }
    private void OnEnable()
    {
        MergeLogic.OnFruitMerge += UpdateScore;
    }
    private void OnDisable()
    {
        MergeLogic.OnFruitMerge -= UpdateScore;
    }
    private void UpdateScore(int fruitID)
    {
        int addScore = fruitID * 2;

        score += addScore;
        tmpScore += addScore;

        if (tmpScore >= 500 && !isShowingBonus)
        {
            isShowingBonus = true;
            StartCoroutine(DelayBonusBG());
        }

        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }

        UpdateUI();
    }   
    private IEnumerator DelayBonusBG()
    {
        blackBG.SetActive(true);
        GameManager.GamePause(true);

        bonusBG.SetActive(true);
        float duration = 0.5f;
        float elapsedTime = 0f;
        while (elapsedTime < duration) 
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / duration);
            bonusBG.transform.localScale = Vector3.Lerp(Vector3.zero, sizeTarget, t);
            yield return null;
        }
        yield return new WaitForSeconds(0.1f);
        goldBG.SetActive(true);
        priceText.text = GoldManager.Instance.gold.ToString();
    }
    private IEnumerator DelayCancleBonus()
    {
        GoldManager.Instance.AddGold(2000);
        priceText.text = GoldManager.Instance.gold.ToString();
        tmpScore -= 500;
        yield return new WaitForSeconds(0.5f);
        bonusBG.SetActive(false);
        blackBG.SetActive(false);
        goldBG.SetActive(false);
        isShowingBonus = false;
        GameManager.GamePause(false);
    }
    public void ConfirmGold()
    {
        FindObjectOfType<FruitPreview>().IgnoreNextRelease();
        StartCoroutine(DelayCancleBonus());
        
    }
    private void UpdateUI()
    {
        scoreText.text = score.ToString();
        highScoreText.text = highScore.ToString();
    }
}
