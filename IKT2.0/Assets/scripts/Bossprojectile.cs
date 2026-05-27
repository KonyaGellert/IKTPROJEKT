using UnityEngine;

public class BossProjectile : MonoBehaviour
{
    public float damage = 20f;
    private float speed = 5f;
    private Vector2 direction;

    public void Initialize(Vector2 dir, float spd, float dmg, float size)
    {
        direction = dir.normalized; // Fontos a normalizálás, hogy a sebesség állandó legyen
        speed = spd;
        damage = dmg;
        transform.localScale = Vector3.one * size;

        // --- EZ A RÉSZ FORDÍTJA EL A LÖVEDÉKET ---
        // Kiszámoljuk az elfordulás szögét a direction (irány) alapján
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        // Az elfordulást beállítjuk (feltételezzük, hogy a lövedék "jobbra" néz az eredeti sprite-ban)
        transform.rotation = Quaternion.Euler(0, 0, angle);
        // ------------------------------------------

        Destroy(gameObject, 5f);
    }

    void Update()
    {
        transform.position += (Vector3)direction * speed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerStats ps = collision.GetComponent<PlayerStats>();
            if (ps != null) ps.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}