using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class Bullet : MonoBehaviour
{
    public float attackPower;

    private void OnCollisionEnter2D (Collision2D collision)
    {
        IDamagable damageable = collision.gameObject.GetComponent<IDamagable>();
        if(damageable != null)
        {
            damageable.health.GetDamage(attackPower);
        }
        Destroy(gameObject);
    }
}
