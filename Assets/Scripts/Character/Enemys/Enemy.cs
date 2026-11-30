using Unity.VisualScripting;
using UnityEngine;

public class Enemy : EntityCharacter
{


    public BaseEnemy_IdleState idleState { get; protected set; }
    public BaseEnemy_WalkState walkState { get; protected set; }
    public BaseEnemy_BattleState battleState { get; protected set; }
    public BaseEnemy_AttackState attackState { get; protected set; }
    public BaseEnemy_DeadState deadState {get;protected set;}

    [Range(0, 2)] public float walkSpeedAnimMultiplier;
    public float timeToQuitIdle = 3;

    [Header("DetectedPlayer")]
    [SerializeField] private LayerMask whatIsPlayer;
    [SerializeField] private Transform targetPlayerCheck;
    public float detectionDistance = 5f;

    [Header("Battle details")]
    public float attackDistance = 2;
    public float battleSpeed = 1.2f;
    public float battleDuration = 5;
    public Vector2 impactAttack;
    public float impactDuration;


    [Header("Refit Enemy")]
    public float minDistancePlayer;
    public Vector2 refitVelocity;
    

    public override void Start()
    {
        base.Start();
        StateMachine.InitStateMachine(idleState);
    }

    public RaycastHit2D PlayerDetected()
    {
        RaycastHit2D hit = Physics2D.Raycast(targetPlayerCheck.position, Vector2.right * lookDirection, detectionDistance, whatIsPlayer | whatIsWall);
        if (hit.collider == null || hit.collider.gameObject.layer != LayerMask.NameToLayer("Player"))
        {
            hit = default;
        }
        return hit;
    }

    public override void OnDrawGizmos()
    {
        base.OnDrawGizmos();
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(targetPlayerCheck.position, targetPlayerCheck.position + Vector3.right * lookDirection * detectionDistance);
    }


}
