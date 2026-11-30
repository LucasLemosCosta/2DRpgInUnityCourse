using UnityEngine;

public class EnemySkeleton : Enemy
{

    public override void Awake()
    {
        base.Awake();
        idleState = new BaseEnemy_IdleState(this,StateMachine,"Idle");
        walkState = new BaseEnemy_WalkState(this,StateMachine,"Walk");
        attackState = new BaseEnemy_AttackState(this,StateMachine,"Attack");
        battleState = new BaseEnemy_BattleState(this,StateMachine,"Battle");
        deadState = new BaseEnemy_DeadState(this,StateMachine,"");
    }


    [ContextMenu("Attack")]
    public void AttackTest()
    {
        StateMachine.ChangeCurrentState(attackState);
    }

}
