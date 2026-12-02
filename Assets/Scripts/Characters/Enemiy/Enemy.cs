using UnityEngine;

[RequireComponent(typeof(Health))]
public abstract class Enemy : MonoBehaviour, IDamagable
{
    public Health health {  get; set; }
    public float attackPower;
    public float pushForce;

    public void Update ()
    {
        if(!health.isAlive)
        {
            Death();
        }
    }
    public abstract void Attack ();
    public abstract void Death ();
}
