using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fruit : MonoBehaviour
{
    private readonly float[] fruitMass =
{
    0.3f,   // Cherry
    0.4f,   // Strawberry
    0.55f,  // Grape
    0.75f,  // Dekopon
    1.0f,   // Orange
    1.35f,  // Apple
    1.8f,   // Pear
    2.4f,   // Peach
    3.2f,   // Pineapple
    4.2f,   // Melon
    5.5f    // Watermelon
};


    public static Action<Fruit> OnFruitClicked;
    public int fruitID;
    public bool isMerged = false;
    private Rigidbody2D rb;
    public bool isCollidion;
    public bool canMerge = false;
    private void Start()
    {

        isCollidion = false;
        rb = GetComponent<Rigidbody2D>();
        rb.mass = fruitMass[fruitID];
        StartCoroutine(DelayMergeLogic());
        
    }
    IEnumerator DelayMergeLogic()
    {
        yield return new WaitForSeconds(0.1f);
        canMerge = true;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        
        if(collision.gameObject.CompareTag("Fruit") || collision.gameObject.CompareTag("Box"))
        {
            isCollidion = true;
        }
        Fruit otherFruit = collision.gameObject.GetComponent<Fruit>();
        
        if (otherFruit == null) return;
        if (!canMerge || !otherFruit.canMerge) return;
        if (fruitID != otherFruit.fruitID) return;
        if (isMerged || otherFruit.isMerged) return;
        isMerged = true;
        otherFruit.isMerged = true;
        Vector3 spawnPos = (transform.position + otherFruit.transform.position) / 2;
        spawnPos.y += 0.3f;
        MergeLogic.Instance.MergeFruits(fruitID + 1, spawnPos);
        if(fruitID < MergeLogic.Instance.maxFruit - 1)
        {
            Destroy(gameObject);
            Destroy(otherFruit.gameObject);
        }

    }
    private void OnEnable()
    {
        GameManager.fruits.Add(this);
    }
    private void OnDestroy()
    {
        GameManager.fruits.Remove(this);
    }
    private void OnMouseDown()
    {
        if (!GameManager.isBoomerClicked && !GameManager.isLevelUpFruit) return;
        OnFruitClicked?.Invoke(this);
    }
}
