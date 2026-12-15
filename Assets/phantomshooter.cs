
using UnityEngine;

public class phantomshooter : MonoBehaviour
{
    [SerializeField]
    GameObject rednotePrefab;

    [SerializeField]
    Transform shootingpoint;

    [SerializeField]
    Transform player;

    [SerializeField]
    float shootCooldown = 2f;

    float shoottimer = 0f;
    SpriteRenderer sr;

    void Update()
{
    if (player != null)
    {
        LookAtPlayer();
    }

    shoottimer -= Time.deltaTime;

    if (shoottimer <= 0)
    {
        Shoot();
        shoottimer = shootCooldown;
    }
}

    void Shoot()
    {
        if (rednotePrefab == null || player == null || shootingpoint == null)
        {
            Debug.LogError("phantom no note... :(");
            return;
        }

        GameObject rednote = Instantiate(
            rednotePrefab,
            shootingpoint.position,
            Quaternion.identity
        );

        Vector2 direction =
            (player.position - shootingpoint.position).normalized;

        rednote.GetComponent<rednoteprojectile>().SetDirection(direction);
    }
    void Start()
{
    sr = GetComponentInChildren<SpriteRenderer>();
}
void LookAtPlayer()
{
    if (player.position.x < transform.position.x)
    {
        sr.flipX = true;
    }
    else
    {
        sr.flipX = false;
    }
}
}

