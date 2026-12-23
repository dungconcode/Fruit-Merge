using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class FruitPreview : MonoBehaviour
{
    public static Action<int, Vector3> OnFruitSpawn;

    [SerializeField] private Sprite[] fruitSprite;
    [SerializeField] private Transform player;

    private float wallLeft = -3.4f;
    private float wallRight = 4.5f;

    private float[] currentScale = {
        0.5f,     // quả 0
        0.6f,   // quả 1
        0.7f,   // quả 2
        0.8f,   // quả 3
        0.9f
    };
    private int currentFruitIndex;
    private float currentOfset;
    private float currentRadius;

    private bool capDrop = true;


    private SpriteRenderer sr;

    private bool ignoreNextRelease = false;

    private AudioManager audioManager;

    private void Awake()
    {
        audioManager = GameObject.FindWithTag("Audio").GetComponent<AudioManager>();
    }
    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        currentFruitIndex = UnityEngine.Random.Range(0,2);
        currentOfset = currentScale[currentFruitIndex];
        FollowPlayer();
        UpdatePreview();
    }
    private void Update()
    {
        if (GameManager.isGameOver ||
        GameManager.isGamePaused ||
        GameManager.isBoomerClicked ||
        GameManager.isLevelUpFruit)
            return;
        else
        {
            if (capDrop)
            {
                FollowPlayer();
                if (Input.touchCount > 0)
                {
                    Touch touch = Input.GetTouch(0);
                    if(touch.phase == TouchPhase.Ended)
                    {
                        if (ignoreNextRelease)
                        {
                            ignoreNextRelease = false;
                            return;
                        }
                        StartCoroutine(DelayToDropFruit());
                    }
                    //if (ignoreNextRelease)
                    //{
                    //    ignoreNextRelease = false;
                    //    return;
                    //}

                    //StartCoroutine(DelayToDropFruit());
                }
            }
        }
        
    }

    public void IgnoreNextRelease()
    {
        ignoreNextRelease = true;
    }

    private void UpdatePreview()
    {
        
        gameObject.GetComponent<SpriteRenderer>().sprite = fruitSprite[currentFruitIndex];
        float scale = 1 * 0.52f * (currentFruitIndex + 1);
        gameObject.transform.localScale = new Vector3(scale, scale, scale);
        currentRadius = scale * 0.05f;
        currentOfset = currentScale[currentFruitIndex];
    }
    
    private void FollowPlayer()
    {
        float x = player.transform.position.x - currentOfset;
        float minX = wallLeft + currentRadius;
        float maxX = wallRight - currentRadius;

        x = Mathf.Clamp(x, minX, maxX);
        transform.position = new Vector3(
            x,
            player.transform.position.y + 0.1f,
            player.transform.position.z);
    }
    IEnumerator DelayToDropFruit()
    {
        capDrop = false;
        audioManager.PlaySFX(audioManager.click);
        sr.enabled = false;
        OnFruitSpawn?.Invoke(currentFruitIndex, transform.position);
        yield return new WaitForSeconds(0.5f);
        currentFruitIndex = UnityEngine.Random.Range(0, fruitSprite.Length);
        UpdatePreview();
        sr.enabled = true;
        capDrop = true;
    }
    private void OnEnable()
    {
        GameManager.OnGameOver += StopSpawn;
    }

    private void OnDisable()
    {
        GameManager.OnGameOver -= StopSpawn;
    }

    private void StopSpawn()
    {
        enabled = false;
    }
}
