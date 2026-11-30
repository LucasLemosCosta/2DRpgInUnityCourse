using UnityEngine;
using Unity.Hierarchy.Editor;
using Unity.VisualScripting;
using System;

public class Entity_Health : MonoBehaviour,IDamage
{
    [Header("Status")]
    [SerializeField] private float maxHealth;
    private float currentHealth;
    private bool isDead = false;

    virtual protected void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        if(currentHealth <= 0f)
        {
            OnDead();
        }
        Debug.Log("Current Health: " + currentHealth);
    }


    virtual protected void OnDead()
    {
        if(isDead) return;
        isDead = true;
    }

}
