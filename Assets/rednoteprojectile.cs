
using UnityEngine;

public class rednoteprojectile : MonoBehaviour
{
    [SerializeField]
    float speed = 5f;

    [SerializeField]
    float lifetime = 4f;

    Vector2 direction;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime);
    }

    public void SetDirection(Vector2 newDirection)
    {
        direction = newDirection;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerhealth health =
                collision.GetComponentInParent<playerhealth>();

            if (health != null)
            {
                health.TakeDamage();
            }

            Destroy(gameObject);
        }
    }
}

