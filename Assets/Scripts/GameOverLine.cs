using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameOverLine : MonoBehaviour
{
    public HashSet<Fruit> fruitsInLine = new HashSet<Fruit>();
    private float gameOverTime = 3f;
    [SerializeField] private float stableSpeed = 0.1f;
    private float timer = 0f;
    private bool isGameOver = false;
    [SerializeField] private float warningDistance = 2f;

    private void Start()
    {
        SetAlphaLine(0f);
    }
    private void SetAlphaLine(float alpha)
    {
        Color c = gameObject.GetComponent<SpriteRenderer>().color;
        c.a = alpha;
        gameObject.GetComponent<SpriteRenderer>().color = c;
    }    
    private void Update()
    {
        if (isGameOver) return;
        bool isWarning = false;
        foreach(Fruit fruit in GameManager.fruits)
        {
            if (fruit == null) continue;
            if (!fruit.isCollidion) continue;
            float y = fruit.GetComponent<Collider2D>().bounds.max.y;
            Rigidbody2D rb = fruit.GetComponent<Rigidbody2D>();
            if (rb != null)
            if (y >= transform.position.y - warningDistance && rb.velocity.magnitude < 0.5f)
            {
                isWarning = true;
                break;
            }
        }
        SetAlphaLine(isWarning ? 0.5f : 0f);
        bool hasStableFruit = false;
        foreach (Fruit fruit in fruitsInLine)
        {
            if (fruit == null)
                continue;

            Rigidbody2D rb = fruit.GetComponent<Rigidbody2D>();

            float centerY = fruit.transform.position.y;

            float lineY = transform.position.y;

            if (centerY > lineY &&
                rb.velocity.magnitude < stableSpeed)
            {
                hasStableFruit = true;
                break;
            }
        }
        if (hasStableFruit)
        {
            timer += Time.deltaTime;
            if (timer >= gameOverTime)
            {
                isGameOver = true;
                GameManager.GameOver();
                Debug.Log("Game Over");
            }
        }
        else
        {
            timer = 0f;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Fruit otherFruit = collision.gameObject.GetComponent<Fruit>();
        if (otherFruit == null) return;
        else
        {
            fruitsInLine.Add(otherFruit);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        Fruit otherFruit = collision.gameObject.GetComponent<Fruit>();
        if (otherFruit == null) return;
        else
        {
            fruitsInLine.Remove(otherFruit);
        }
        if(fruitsInLine.Count == 0)
        {
            timer = 0f;
        }

    }
}
