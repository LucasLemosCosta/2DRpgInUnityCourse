using UnityEngine;

public class BaseEnemy_DeadState : EnemyState
{
    public BaseEnemy_DeadState(Enemy enemy, StateMachine stateMachine, string stateBoolName) : base(enemy, stateMachine, stateBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        enemy.SetVelocity(0,6f);
    }


}
