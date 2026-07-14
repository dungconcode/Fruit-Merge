using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MergeLogic : MonoBehaviour
{
    private AudioManager audioManager;
    public static MergeLogic Instance;
    public static Action<int> OnFruitMerge;
    [SerializeField] private Fruit_Data[] fruit_Datas;
    public int maxFruit => fruit_Datas.Length - 1;
    [SerializeField] private GameObject efectPrefabs;
    private void Awake()
    {
        Instance = this;
        audioManager = GameObject.FindWithTag("Audio").GetComponent<AudioManager>();
    }
    public void MergeFruits(int fruitID, Vector3 spawnPos)
    {
        if(fruitID >= fruit_Datas.Length) return;
        StartCoroutine(DelayEffect(fruitID, spawnPos));
    }
    IEnumerator DelayEffect(int fruitID, Vector3 spawnPos)
    {
        GameObject effect = Instantiate(efectPrefabs, spawnPos, Quaternion.identity);
        effect.transform.localScale = Vector3.one * fruit_Datas[fruitID].fruitSize;
        SpriteRenderer sr = effect.GetComponent<SpriteRenderer>();
        sr.color = fruit_Datas[fruitID].fuitColor;
        audioManager.PlaySFX(audioManager.merge);
        yield return new WaitForSeconds(0.01f);
        GameObject New_fruit = Instantiate(fruit_Datas[fruitID].fruitPrefabs, spawnPos, Quaternion.identity);
        Rigidbody2D rb = New_fruit.GetComponent<Rigidbody2D>();
        rb.velocity = Vector2.zero;
        Collider2D col = New_fruit.GetComponent<Collider2D>();

        Collider2D hit = Physics2D.OverlapBox(
            col.bounds.center,
            col.bounds.size,
            0,
            LayerMask.GetMask("Wall")
        );
        OnFruitMerge?.Invoke(fruitID);
        Destroy(effect);
    }    
}
