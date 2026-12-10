using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PabloMovement : MonoBehaviour
{
    [Header("Movement & Jump")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float jumpSpeed = 8f;
    [SerializeField] private float risingGravity = 16f;
    [SerializeField] private float fallingGravity = 22f;

    [Header("Wall Jump")]
    public bool canWallJump = false;
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private float wallSlideSpeed = -1.5f;
    [SerializeField] private float wallJumpUpForce = 12.5f;
    [SerializeField] private float wallJumpAwayForce = 8.5f;
    [SerializeField] private float wallInputLockTime = 0.18f;
    [SerializeField] private float wallContactWindow = 0.14f;

    [Header("Held Plunger")]
    [SerializeField] private Transform plunger;
    [SerializeField] private Vector3 wallGripAngles;

    private CharacterController controller;
    private PabloAttack attack;
    private Vector3 velocity;

    private Vector3 wallNormal;
    private Collider wall;
    private Collider lastWall;
    private float wallTime;
    private float lockTime;
    private bool touchedWall;
    private bool playedPop;

    private Animator anim;
    private Quaternion modelTurn;
    private bool facedWall;

    private Quaternion carryGrip;
    private bool usingWallGrip;

    private bool IsAttacking => attack != null && attack.IsAttacking;
    private bool HasWallContact => !controller.isGrounded && wallTime > 0f;

    public bool IsHoldingWall { get; private set; }

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        attack = GetComponent<PabloAttack>();
        if (TryGetComponent(out PabloAnimation animation) && animation.animator != null)
        {
            anim = animation.animator;
            modelTurn = anim.transform.localRotation;
        }

        if (plunger != null)
        {
            carryGrip = plunger.localRotation;
        }
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        float dt = Time.deltaTime;

        UpdateContact(dt);
        Vector3 move = ApplyMoveInput(keyboard, dt);
        bool wallJumped = HandleJumpInput(keyboard);
        Fall(move, dt);

        touchedWall = false;
        controller.Move(velocity * dt);

        UpdateWallHold(!wallJumped && CanHoldWall(move));
    }

    void LateUpdate()
    {
        UpdateWallFacing();
        UpdatePlunger();
    }

    // Movement and jumping
    private Vector3 ApplyMoveInput(Keyboard keyboard, float dt)
    {
        if (IsAttacking)
        {
            velocity.x = 0f;
            velocity.z = 0f;
            lockTime = Mathf.Max(0f, lockTime - dt);
            return Vector3.zero;
        }

        if (lockTime > 0f)
        {
            lockTime -= dt;
            return Vector3.zero;
        }

        Vector3 move = GetCameraRelativeDirection(keyboard);
        velocity.x = move.x * moveSpeed;
        velocity.z = move.z * moveSpeed;

        if (move != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(move);
        }

        return move;
    }

    private Vector3 GetCameraRelativeDirection(Keyboard keyboard)
    {
        if (keyboard == null)
        {
            return Vector3.zero;
        }

        float cameraY = Camera.main != null ? Camera.main.transform.eulerAngles.y : 0f;
        Quaternion cameraTurn = Quaternion.Euler(0f, cameraY, 0f);
        Vector3 direction = Vector3.zero;

        if (keyboard.wKey.isPressed) direction += cameraTurn * Vector3.forward;
        if (keyboard.sKey.isPressed) direction += cameraTurn * Vector3.back;
        if (keyboard.aKey.isPressed) direction += cameraTurn * Vector3.left;
        if (keyboard.dKey.isPressed) direction += cameraTurn * Vector3.right;

        return direction.normalized;
    }

    // A wall jump clears the wall hold for that frame.
    private bool HandleJumpInput(Keyboard keyboard)
    {
        if (IsAttacking || keyboard == null || !keyboard.spaceKey.wasPressedThisFrame)
        {
            return false;
        }

        if (!controller.isGrounded)
        {
            return TryWallJump();
        }

        velocity.y = jumpSpeed;
        return false;
    }

    private bool TryWallJump()
    {
        if (!canWallJump || !HasWallContact || wall == null || wall == lastWall)
        {
            return false;
        }

        velocity = wallNormal * wallJumpAwayForce + Vector3.up * wallJumpUpForce;
        lastWall = wall;
        wall = null;
        wallTime = 0f;
        lockTime = wallInputLockTime;

        Vector3 away = Vector3.ProjectOnPlane(wallNormal, Vector3.up);
        if (away != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(away);
        }

        return true;
    }

    // Wall contact and sliding
    private void UpdateContact(float dt)
    {
        wallTime = Mathf.Max(0f, wallTime - dt);

        if (controller.isGrounded && velocity.y <= 0f)
        {
            velocity.y = -2f;
            lastWall = null;
            wallTime = 0f;
        }

        if (wallTime <= 0f)
        {
            wall = null;
        }
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        bool hitsWall = ((1 << hit.gameObject.layer) & wallLayer) != 0;
        if (hitsWall && !controller.isGrounded && Mathf.Abs(hit.normal.y) < 0.25f)
        {
            touchedWall = true;
            wallNormal = hit.normal;
            wall = hit.collider;
            wallTime = wallContactWindow;
        }
    }

    private bool CanHoldWall(Vector3 move) =>
        !IsAttacking && canWallJump && HasWallContact
        && (lockTime <= 0f || wall != lastWall)
        && Vector3.Dot(move, wallNormal) <= 0.1f;

    private void Fall(Vector3 move, float dt)
    {
        if (CanHoldWall(move))
        {
            Vector3 away = Vector3.ProjectOnPlane(wallNormal, Vector3.up).normalized;
            // Press into the wall so Pablo stays on it when movement input is released.
            velocity = Vector3.ProjectOnPlane(velocity, away) - away * 2f;
            if (velocity.y <= wallSlideSpeed)
            {
                velocity.y = wallSlideSpeed;
                return;
            }
        }

        velocity.y -= (velocity.y > 6f ? risingGravity : fallingGravity) * dt;
    }

    // Wall hold animation and sound
    private void UpdateWallHold(bool canHold)
    {
        IsHoldingWall = canHold && touchedWall;

        // Brief gaps in wall contact should not repeat the pop.
        if (!canHold)
        {
            playedPop = false;
        }
        else if (IsHoldingWall && !playedPop)
        {
            playedPop = true;
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.Play(AudioManager.SoundType.Plunger);
            }
        }

        if (anim != null && plunger != null)
        {
            anim.SetBool("OnWall", IsHoldingWall);
        }
    }

    private void UpdateWallFacing()
    {
        if (anim != null && IsHoldingWall)
        {
            Vector3 towardWall = Vector3.ProjectOnPlane(-wallNormal, Vector3.up);
            anim.transform.rotation = Quaternion.LookRotation(towardWall) * modelTurn;
            facedWall = true;
        }
        else if (facedWall)
        {
            anim.transform.localRotation = modelTurn;
            facedWall = false;
        }
    }

    // Held plunger visibility and grip
    private void UpdatePlunger()
    {
        if (plunger == null)
        {
            return;
        }

        if (plunger.gameObject.activeSelf != canWallJump)
        {
            plunger.gameObject.SetActive(canWallJump);
        }

        UpdatePlungerGrip();
    }

    private void UpdatePlungerGrip()
    {
        if (usingWallGrip == IsHoldingWall)
        {
            return;
        }

        usingWallGrip = IsHoldingWall;
        plunger.localRotation = usingWallGrip ? Quaternion.Euler(wallGripAngles) : carryGrip;
    }
}
