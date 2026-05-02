using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float moveSpeed = 8f;
    [SerializeField] VirtualJoystick joystick;
    [SerializeField] Transform cameraTransform;
    [SerializeField] bool freezeRotationXZ = true;

    Rigidbody _rb;

    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        if (freezeRotationXZ)
        {
            _rb.constraints |= RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        }
    }

    void FixedUpdate()
    {
        Vector2 input = joystick != null ? joystick.Direction : Vector2.zero;
        float inputMag = input.magnitude;
        if (inputMag < 0.01f)
        {
            Vector3 vStop = _rb.linearVelocity;
            _rb.linearVelocity = new Vector3(0f, vStop.y, 0f);
            return;
        }

        Vector3 moveDir = GetWorldMoveDirection(input.normalized);
        float scale = Mathf.Clamp01(inputMag);
        Vector3 horizontal = moveDir * (moveSpeed * scale);
        Vector3 v = _rb.linearVelocity;
        _rb.linearVelocity = new Vector3(horizontal.x, v.y, horizontal.z);
    }

    Vector3 GetWorldMoveDirection(Vector2 normalizedInput)
    {
        if (cameraTransform != null)
        {
            Vector3 forward = cameraTransform.forward;
            forward.y = 0f;
            forward.Normalize();
            Vector3 right = cameraTransform.right;
            right.y = 0f;
            right.Normalize();
            return (right * normalizedInput.x + forward * normalizedInput.y).normalized;
        }

        return new Vector3(normalizedInput.x, 0f, normalizedInput.y).normalized;
    }
}
