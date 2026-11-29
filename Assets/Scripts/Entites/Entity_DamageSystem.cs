using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class Entity_DamageSystem : MonoBehaviour
{

    [Header("Damage Settings")]
    [SerializeField] private float damage = 5f;
    [SerializeField] private LayerMask whatIsTarget;

    [Header("Damage Area")]
    [SerializeField] private float areaSize = 1f;
    [SerializeField] private Transform sourceAreaDamage;

    [SerializeField] private Collider2D[] listHit = new Collider2D[100];
    
    private void Awake()
    {
        if(sourceAreaDamage == null) sourceAreaDamage = transform;
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(sourceAreaDamage.position,areaSize);     
    }

    public void ApplyDamage()
    {
        foreach(Collider2D collider in GetTargetCollider())
        {
            collider.GetComponent<IDamage>().TakeDamage(damage);
        }
    }

    private Collider2D[] GetTargetCollider()
    {
        Collider2D[] hit = Physics2D.OverlapCircleAll(sourceAreaDamage.position,areaSize,whatIsTarget);
        listHit = hit;
        return hit;
    }
}
