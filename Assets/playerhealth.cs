
using UnityEngine;
using UnityEngine.UI;

public class playerhealth : MonoBehaviour
{
    [SerializeField]
    int health = 3;

    [SerializeField]
    Image[] hearts;

    public void TakeDamage()
    {
        health--;

        Debug.Log("Christine health: " + health);

        UpdateHearts();

        if (health <= 0)
        {
            Debug.Log("Christine has died!");
            //game over...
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

