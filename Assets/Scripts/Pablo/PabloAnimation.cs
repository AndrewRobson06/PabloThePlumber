using UnityEngine;

// Read movement after PabloMovement has moved the Character Controller.
[DefaultExecutionOrder(10)]
[RequireComponent(typeof(CharacterController))]
public class PabloAnimation : MonoBehaviour
{
    public Animator animator;

    private CharacterController player;

    void Awake()
    {
        player = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (animator == null)
        {
            return;
        }

        Vector3 velocity = player.velocity;
        Vector3 flatVelocity = new Vector3(velocity.x, 0f, velocity.z);
        animator.SetBool("Moving", flatVelocity.magnitude > 0.1f);
        animator.SetBool("Grounded", player.isGrounded);
        animator.SetBool("Rising", velocity.y > 0.05f);
    }

    public void PlayHit()
    {
        animator.SetTrigger("Hit");
    }

    public void SetHolding(bool holding)
    {
        animator.SetBool("Holding", holding);
    }
}
