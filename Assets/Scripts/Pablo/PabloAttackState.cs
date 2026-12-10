using UnityEngine;

public class PabloAttackState : StateMachineBehaviour
{
    [SerializeField, Range(0f, 1f)] private float hitTime = 0.67f;

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo state, int layer)
    {
        if (state.normalizedTime < hitTime)
        {
            return;
        }

        PabloAttack attack = animator.GetComponentInParent<PabloAttack>();
        if (attack != null)
        {
            attack.HitEnemies();
        }
    }

    public override void OnStateExit(Animator animator, AnimatorStateInfo state, int layer)
    {
        PabloAttack attack = animator.GetComponentInParent<PabloAttack>();
        if (attack == null)
        {
            return;
        }

        // A long frame can finish the clip before its next update.
        if (state.normalizedTime >= hitTime)
        {
            attack.HitEnemies();
        }

        attack.FinishAttack();
    }
}
