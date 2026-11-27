using UnityEditor.Search;
using UnityEngine;

public class BaseEnemy_BattleState : EnemyState
{

    private Transform player;
    private float lastTimeEnterInBattleState;

    public BaseEnemy_BattleState(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
    }

    override public void Enter()
    {
        base.Enter();
        if(ShouldRefit())
        {
            rb.linearVelocity = new Vector2(enemy.refitVelocity.x * -DirectionPlayer() , enemy.refitVelocity.y);
            enemy.HandleFlip(DirectionPlayer());
        }
        lastTimeEnterInBattleState = Time.time;
        if (player == null) player = enemy.PlayerDetected().transform;



        
    }
    public override void UpdateState()
    {
        base.UpdateState();

        if (DistancePlayer() < enemy.attackDistance && enemy.PlayerDetected())
        {
            if(!ShouldRefit()) enemy.SetVelocity(0,0);
            stateMachine.ChangeCurrentState(enemy.attackState);
        }
        else
            enemy.SetVelocity(DirectionPlayer() * enemy.battleSpeed, rb.linearVelocityY);
        anim.SetFloat("xVelocity", rb.linearVelocityX);
        anim.SetFloat("battleSpeedMultipliar", enemy.battleSpeed / enemy.speed);


    }
    protected override void HandleTransitionState()
    {
        base.HandleTransitionState();

        if(BattleStateOver())
            stateMachine.ChangeCurrentState(enemy.idleState);
    }
    private bool ShouldRefit() => DistancePlayer() < enemy.minDistancePlayer;
    private float DistancePlayer()
    {
        float distance = player == null ?
        float.MaxValue : Mathf.Abs(player.position.x - enemy.transform.position.x);
        return distance;
    }
    private bool BattleStateOver()
    {
        bool isOver = false;
        float elapsedTime = Time.time - lastTimeEnterInBattleState;

        if (elapsedTime > enemy.battleDuration) isOver = true;
        return isOver;
    }
    private int DirectionPlayer()
    {
        int direction = 1;
        if (player != null)
            direction = player.position.x - enemy.transform.position.x > 0 ? 1 : -1;
        return direction;
    }




}
