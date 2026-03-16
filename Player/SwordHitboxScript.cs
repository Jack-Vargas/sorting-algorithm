using UnityEngine;

public class SwordHitboxScript : MonoBehaviour
{
    public PlayerAttack script;

    public void OnTriggerEnter2D(Collider2D collision)
    {
        //Debug.Log("enemy hit");
        script.DealDamage(collision.gameObject);
    }
}
