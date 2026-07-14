using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BoomPowerUp : MonoBehaviour
{
    public Button button;
    public int count;

    [SerializeField] private GameObject selectBG;
    [SerializeField] private BuyPowerUpManager buyManager;
    AudioManager audioManager;

    private void Awake()
    {
        audioManager = GameObject.FindWithTag("Audio").GetComponent<AudioManager>();
    }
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
        if (GameManager.isBoomerClicked)
        {
            Cancel();
            return;
        }

        if (count <= 0)
        {
            GameManager.GamePause(true);
            buyManager.Open(PowerUpType.Boom);
            return;
        }

        selectBG.SetActive(true);
        GameManager.BoomerClick();
    }

    void OnFruitClicked(Fruit fruit)
    {
        if (!GameManager.isBoomerClicked) return;

        StartCoroutine(DestroyFruit(fruit));
    }

    IEnumerator DestroyFruit(Fruit fruit)
    {
        audioManager.PlaySFX(audioManager.boom);
        Destroy(fruit.gameObject);

        count--;

        yield return new WaitForSeconds(.1f);

        GameManager.DisableBoomerClick();
        selectBG.SetActive(false);
        GameManager.GamePause(false);
    }

    void Cancel()
    {
        GameManager.DisableBoomerClick();
        selectBG.SetActive(false);
    }
}