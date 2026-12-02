using UnityEngine;

public class Scarecrow_Enemy : Enemy
{
    public GameObject PumpkinShellPref;
    public Transform attackPoint_1;
    public Transform attackPoint_2;
    [SerializeField] private float  _throwPower;
    [SerializeField] private float _recahrgeTimer;
    private float _lastAttack;

    private void Awake ()
    {
        _lastAttack = Time.time;
        health = GetComponent<Health>();
    }

    private void Update ()
    {
        base.Update ();
        if(_lastAttack + _recahrgeTimer <= Time.time)
        {
            Attack();
            _lastAttack = Time.time;
        }
    }
    public override void Attack ()
    {
        int dirvariant = Random.Range(0, 2);
        float throwPower = _throwPower + Random.Range(-1, 1);
        Vector3 point = dirvariant == 0 ? attackPoint_1.position : attackPoint_2.position;
        GameObject shell = Instantiate(PumpkinShellPref, point, new Quaternion());
        shell.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(
            dirvariant * dirvariant == 0 ? -1 : 1,
            throwPower);
        shell.GetComponent<Bullet>().attackPower = attackPower;
    }
    public override void Death ()
    {
        Destroy(gameObject);
    }
    private void OnCollisionEnter2D (Collision2D collision)
    {
        IDamagable damageable = collision.gameObject.GetComponent<IDamagable>();
        if(damageable != null)
        {
            damageable.health.GetDamage(attackPower);
            Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();
            Debug.Log((collision.transform.position - transform.position) * _throwPower);
            rb.linearVelocity = new Vector2(
                ((collision.transform.position - transform.position) * pushForce).x ,
                (collision.rigidbody.linearVelocity.y + 1f) * pushForce / 2);
        }
    }
}
