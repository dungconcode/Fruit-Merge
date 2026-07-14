using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public enum PowerUpType
{
    Boom = 0,
    LevelUp = 1,
    Shake = 2
}
public class BuyPowerUpManager : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private GameObject buyPanel;
    [SerializeField] private GameObject blackBG;
    [SerializeField] private GameObject goldBG;
    [SerializeField] private Text priceText;

    [Header("-------------------------------------")]
    private PowerUpType currentPowerUpType;
    [SerializeField] private Sprite[] sprites;
    
    private void Start()
    {
        goldBG.SetActive(false);
        buyPanel.SetActive(false);
        blackBG.SetActive(false);
    }
    public void Open(PowerUpType type)
    {
        currentPowerUpType = type;
        buyPanel.SetActive(true);
        blackBG.SetActive(true);
        goldBG.SetActive(true);
        priceText.text = GoldManager.Instance.gold.ToString();
        switch (type)
        {
            case PowerUpType.Boom:
                icon.sprite = sprites[0];
                break;
            case PowerUpType.LevelUp:
                icon.sprite = sprites[1];
                break;
            case PowerUpType.Shake:
                icon.sprite = sprites[2];
                break;
        }
    }
    public void Buy()
    {
        int price = 0;
        switch(currentPowerUpType)
        {
            case PowerUpType.Boom:
                price = 200;
                break;
            case PowerUpType.LevelUp:
                price = 200;
                break;
            case PowerUpType.Shake:
                price = 200;
                break;
        }
        if(!GoldManager.Instance.SpendGold(price))
        {
            Debug.Log("Not enough gold");
            return;
        }
        switch(currentPowerUpType)
        {
            case PowerUpType.Boom:
                PowerUpManager.Instance.boom.count++;
                PowerUpManager.Instance.boom.Click();
                break;
            case PowerUpType.LevelUp:
                PowerUpManager.Instance.levelUp.count++;
                PowerUpManager.Instance.levelUp.Click();
                break;
            case PowerUpType.Shake:
                PowerUpManager.Instance.shake.count++;
                PowerUpManager.Instance.shake.Click();
                break;
        }
        FindObjectOfType<FruitPreview>().IgnoreNextRelease();
        GameManager.GamePause(false);
        buyPanel.SetActive(false);
        blackBG.SetActive(false);
        goldBG.SetActive(false);
    }
    public void Cancel()
    {
        GameManager.GamePause(false);
        FindObjectOfType<FruitPreview>().IgnoreNextRelease();
        buyPanel.SetActive(false);
        blackBG.SetActive(false);
        goldBG.SetActive(false);
    }
}
