using UnityEngine;

public class Enemy_Heath : Entity_Health
{
    private Enemy enemy;
    protected override void Awake()
    {
        base.Awake();
        enemy = GetComponent<Enemy>();
    }
    protected override void OnDead()
    {
        base.OnDead();
        
        enemy.StateMachine.ChangeCurrentState(enemy.deadState);
        GetComponent<Collider2D>().enabled = false;
    }
}
