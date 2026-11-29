
using UnityEngine;

public class EntityAnimationController : MonoBehaviour
{

    private EntityCharacter character;
    private Entity_DamageSystem damageSystem;

    private void Awake()
    {
        character = GetComponentInParent<EntityCharacter>();
        damageSystem = GetComponentInParent<Entity_DamageSystem>();

    }
    public void AnimationAttackEnd()
    {
        character.CallStateAnimationTrigger();

    }
    public void ApplyDamage()
    {
        damageSystem.ApplyDamage();
    }
}
