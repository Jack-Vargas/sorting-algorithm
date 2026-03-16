using UnityEngine;

public class PlayerProjectile : MonoBehaviour
{
    public float speed;
    public int damage;
    public Rigidbody2D rb2d;

    public void Start()
    {
        rb2d.linearVelocity = transform.right * speed;
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        /*EnemyController2D Enemy = other.gameObject.GetComponent<EnemyController2D>();
        if (Enemy != null)
        {
            
                Enemy.Damage(damage); //placeholder names
            
        }
        */

        if (other.collider.TryGetComponent<EnemyController2D>(out var enemy))
        {
            enemy.Damage(damage, transform.position); // projectile is the hit source
            Destroy(gameObject);
            return;
        }

        var E = other.gameObject.GetComponent<IHasHealth>();
        if (E != null)
        {
            E.TakeDamage(damage);
        }

        Destroy(gameObject);
    }

}
