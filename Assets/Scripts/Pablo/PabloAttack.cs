using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
[RequireComponent(typeof(PabloMovement), typeof(PabloAnimation))]
[DefaultExecutionOrder(-10)]
public class PabloAttack : MonoBehaviour
{
    [SerializeField] private Vector3 hitOffset = new Vector3(0f, 0.85f, 1.1f);
    [SerializeField] private Vector3 hitSize = new Vector3(1.6f, 1.7f, 1.6f);

    private static readonly int HitStateId = Animator.StringToHash("Base Layer.Hit");

    private PabloMovement movement;
    private PabloAnimation animation;
    private bool checkedHitbox;

    public bool IsAttacking { get; private set; }

    private bool AnimatorReady => animation.animator != null && animation.animator.isActiveAndEnabled;

    private void Awake()
    {
        movement = GetComponent<PabloMovement>();
        animation = GetComponent<PabloAnimation>();
    }

    private void Update()
    {
        if (IsAttacking)
        {
            if (PabloHealth.isDead || !AnimatorReady)
            {
                FinishAttack();
            }

            return;
        }

        Mouse mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame)
        {
            TryAttack();
        }
    }

    public bool TryAttack()
    {
        if (!isActiveAndEnabled || IsAttacking || PabloHealth.isDead || movement.IsHoldingWall)
        {
            return false;
        }

        if (!AnimatorReady || !animation.animator.HasState(0, HitStateId))
        {
            return false;
        }

        checkedHitbox = false;
        IsAttacking = true;
        animation.PlayHit();
        return true;
    }

    internal void HitEnemies()
    {
        if (!IsAttacking || checkedHitbox || PabloHealth.isDead)
        {
            return;
        }

        checkedHitbox = true;
        Vector3 center = transform.TransformPoint(hitOffset);
        Vector3 halfSize = hitSize / 2f;
        Collider[] colliders = Physics.OverlapBox(center, halfSize, transform.rotation, Physics.AllLayers,
            QueryTriggerInteraction.Collide);

        // One enemy can have several colliders. Add succeeds only once per enemy.
        var enemiesHit = new HashSet<Enemy>();
        foreach (Collider collider in colliders)
        {
            Enemy enemy = collider.GetComponentInParent<Enemy>();
            if (enemy != null && enemy.gameObject.activeInHierarchy && enemiesHit.Add(enemy))
            {
                enemy.TakeDamage(1);
            }
        }
    }

    internal void FinishAttack()
    {
        IsAttacking = false;
    }

    private void OnDisable()
    {
        FinishAttack();
    }
}
