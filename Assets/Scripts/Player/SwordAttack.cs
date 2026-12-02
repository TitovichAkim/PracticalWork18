using UnityEngine;

public class SwordAttack : MonoBehaviour
{
    [SerializeField]private Player _player;
    private void Awake ()
    {
        _player = GetComponentInParent<Player>();
    }
    public void OnTriggerEnter2D (Collider2D collision)
    {
        IDamagable damageable = collision.gameObject.GetComponent<IDamagable>();
        if (damageable != null )
        {
            damageable.health.GetDamage(_player.attackPower);
        }
    }
}
