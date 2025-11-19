using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Bullet Settings")]
    public float lifeTime = 3f;

    private Hit hitComponent;
    private float timer;

    void Start()
    {
        timer = lifeTime;
    }

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Bullet otherBullet = other.GetComponent<Bullet>();
        Destroy(gameObject);
    }
}