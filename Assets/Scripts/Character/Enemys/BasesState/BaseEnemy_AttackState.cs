using UnityEngine;

public class BaseEnemy_AttackState : EnemyState
{
    public BaseEnemy_AttackState(Enemy enemy, StateMachine stateMachine, string stateBoolName) : base(enemy, stateMachine, stateBoolName)
    {
    }
    public override void UpdateState()
    {
        base.UpdateState();
        if (animationTrigger)
        {

            stateMachine.ChangeCurrentState(enemy.battleState);
        }
    }

    public override void Exit()
    {
        base.Exit();
        enemy.SetVelocity(0,0);
    }

}
