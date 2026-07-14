using System.Collections;
using UnityEngine;

public class ShakePowerUp : MonoBehaviour
{
    public int count;

    [SerializeField] private BuyPowerUpManager buyManager;

    public void Click()
    {
        if (count <= 0)
        {
            GameManager.GamePause(true);
            buyManager.Open(PowerUpType.Shake);
            return;
        }

        StartCoroutine(Shake());
    }

    IEnumerator Shake()
    {
        GameManager.GamePause(true);

        float force = 5;

        AddForce(Vector2.left * force);

        yield return new WaitForSeconds(.1f);

        AddForce(Vector2.right * force * 2);

        yield return new WaitForSeconds(.1f);

        AddForce(Vector2.left * force);

        yield return new WaitForSeconds(2f);

        count--;

        GameManager.GamePause(false);
    }

    void AddForce(Vector2 force)
    {
        foreach (Fruit fruit in GameManager.fruits)
        {
            if (fruit == null) continue;

            Rigidbody2D rb = fruit.GetComponent<Rigidbody2D>();

            rb.AddForce(
                new Vector2(force.x, 5),
                ForceMode2D.Impulse);
        }
    }
}