using UnityEngine;
using UnityEngine.InputSystem;
//testing pulling to branches
public class PabloCamera : MonoBehaviour
{
    [Header("Target")]
    public Transform target;
    public float aimHeight = 1f;

    [Header("Mouse Orbit")]
    public float turnSpeed = 0.2f;
    public float tiltSpeed = 0.15f;
    public float startTurn = 0f;
    public float startTilt = 35f;
    public float minTilt = 10;
    public float maxTilt = 50;

    [Header("Camera Lag")]
    [Min(0f)] public float moveLag = 1f;
    [Min(0f)] public float lookLag = 1f;
    [Min(0f)] public float lagDistance = 1f;

    [Header("Spring Arm")]
    [Min(0f)] public float armLength = 7f;
    [Min(0f)] public float checkRadius = 0.35f;
    public LayerMask wallLayers;

    private float tilt;
    private float turn;

    private Vector3 followPoint;
    private Vector3 moveVelocity;
    private Vector3 lookAngles;
    private Vector3 lookVelocity;

    void Start()
    {
        if (target != null)
        {
            followPoint = target.position;
        }

        tilt = Mathf.Clamp(startTilt, minTilt, maxTilt);
        turn = startTurn;
        lookAngles = new Vector3(tilt, turn, 0f);
    }

    void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        ReadCameraInput();
        ApplyCameraLag();
        PositionCamera();
    }

    void ReadCameraInput()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null)
        {
            return;
        }

        Vector2 mouseMove = mouse.delta.ReadValue();
        turn += mouseMove.x * turnSpeed;
        tilt -= mouseMove.y * tiltSpeed;
        tilt = Mathf.Clamp(tilt, minTilt, maxTilt);
    }

    void ApplyCameraLag()
    {
        Vector3 targetPosition = target.position;
        if (moveLag <= 0f)
        {
            followPoint = targetPosition;
            moveVelocity = Vector3.zero;
        }
        else
        {
            float moveTime = 0.10f * moveLag;
            followPoint = Vector3.SmoothDamp(
                followPoint, targetPosition, ref moveVelocity, moveTime);

            Vector3 lagOffset = followPoint - targetPosition;
            followPoint = targetPosition + Vector3.ClampMagnitude(lagOffset, lagDistance);
        }

        Vector3 targetAngles = new Vector3(tilt, turn, 0f);
        if (lookLag <= 0f)
        {
            lookAngles = targetAngles;
            lookVelocity = Vector3.zero;
        }
        else
        {
            float lookTime = 0.08f * lookLag;
            lookAngles = Vector3.SmoothDamp(
                lookAngles, targetAngles, ref lookVelocity, lookTime);
        }

        lookAngles.x = Mathf.Clamp(lookAngles.x, minTilt, maxTilt);
    }

    void PositionCamera()
    {
        Vector3 aimPoint = followPoint + Vector3.up * aimHeight;
        transform.eulerAngles = lookAngles;

        Vector3 armDirection = -transform.forward;
        float safeDistance = armLength;

        // Shorten the arm when a wall is in the way
        RaycastHit hit;
        if (Physics.SphereCast(aimPoint, checkRadius, armDirection,
            out hit, armLength, wallLayers, QueryTriggerInteraction.Ignore))
        {
            safeDistance = hit.distance;
        }

        transform.position = aimPoint + armDirection * safeDistance;
    }
}
