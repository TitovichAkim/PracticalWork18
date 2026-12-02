using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    public event Action GetDamageAction;
    public bool isAlive;
    [SerializeField] private float maxHealth;
    [SerializeField] private float currentHealth;
    public float relativeHealth => currentHealth / maxHealth;
    private void Awake ()
    {
        currentHealth = maxHealth;
        isAlive = true;
    }
    public void GetDamage (float damage)
    {
        GetDamageAction?.Invoke();
        currentHealth -= damage;
        if(currentHealth <= 0) 
        {
            isAlive = false;
        }
    }
}
