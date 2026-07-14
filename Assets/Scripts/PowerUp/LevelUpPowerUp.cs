using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LevelUpPowerUp : MonoBehaviour
{
    public Button button;
    public int count;
    [SerializeField] private GameObject selectBG;
    [SerializeField] private BuyPowerUpManager buyManager;

    private void OnEnable()
    {
        Fruit.OnFruitClicked += OnFruitClicked;
    }

    private void OnDisable()
    {
        Fruit.OnFruitClicked -= OnFruitClicked;
    }

    public void Click()
    {

        if (GameManager.isLevelUpFruit)
        {
            Cancel();
            return;
        }

        if (count <= 0)
        {
            GameManager.GamePause(true);
            buyManager.Open(PowerUpType.LevelUp);
            return;
        }

        selectBG.SetActive(true);
        GameManager.LevelUpClick();
    }

    void OnFruitClicked(Fruit fruit)
    {
        if (!GameManager.isLevelUpFruit) return;

        StartCoroutine(LevelUp(fruit));
    }

    IEnumerator LevelUp(Fruit fruit)
    {
        MergeLogic.Instance.MergeFruits(
            fruit.fruitID + 1,
            fruit.transform.position);

        Destroy(fruit.gameObject);

        count--;

        yield return new WaitForSeconds(.2f);

        GameManager.DisableLevelUp();
        selectBG.SetActive(false);
        GameManager.GamePause(false);
    }

    void Cancel()
    {
        GameManager.DisableLevelUp();
        selectBG.SetActive(false);
    }
}