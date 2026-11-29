using UnityEngine;
using Unity.Hierarchy.Editor;
using Unity.VisualScripting;
using System;

public class Entity_Health : MonoBehaviour,IDamage
{
    [Header("Status")]
    [SerializeField] private float maxHealth;
    private float currentHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        Debug.Log("Current Health: " + currentHealth);
    }

}
