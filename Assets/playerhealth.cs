
using UnityEngine;
using UnityEngine.UI;

public class playerhealth : MonoBehaviour
{
    [SerializeField]
    int health = 3;

    [SerializeField]
    Image[] hearts;


    [SerializeField]
    float deathHeight = -10f;

    void Update()
    {
        if (transform.position.y < deathHeight)
        {
            Die();
        }
    }
    public void Die()
    {
        Debug.Log("Christine has died!");
        // Game Over 
    }
    public void TakeDamage()
    {
        health--;

        Debug.Log("Christine health: " + health);

        UpdateHearts();

        if (health <= 0)
        {
            Die();
        }

    }

    void UpdateHearts()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].enabled = i < health;
        }
    }
}

