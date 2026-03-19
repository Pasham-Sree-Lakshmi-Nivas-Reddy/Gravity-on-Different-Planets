using UnityEngine;

public class PendulumRope : MonoBehaviour
{
    [Header("Pendulum Settings")]
    public Rigidbody bob;              // Assign your sphere (bob)
    public Transform pivot;            // Assign your Beam or pivot point
    public float ropeLength = 2f;      // Distance from pivot to bob
    public float pushForce = 0.6f;     // Force to start swinging
    public float damping = 0.02f;      // Air resistance

    private Vector3 startPosition;
    private Quaternion startRotation;
    private bool isSwinging = false;

    void Start()
    {
        if (bob != null)
        {
            startPosition = bob.transform.position;
            startRotation = bob.transform.rotation;
        }
    }

    void FixedUpdate()
    {
        if (!isSwinging || bob == null || pivot == null) return;

        // Rope constraint (keeps fixed distance)
        Vector3 direction = bob.position - pivot.position;
        float currentLength = direction.magnitude;
        direction.Normalize();

        Vector3 targetPosition = pivot.position + direction * ropeLength;
        Vector3 correction = targetPosition - bob.position;
        bob.AddForce(correction * 50f, ForceMode.Acceleration);

        // Damping
        bob.velocity *= (1f - damping * Time.fixedDeltaTime);
    }

    public void StartSwing()
    {
        if (bob == null) return;

        isSwinging = true;
        bob.velocity = Vector3.zero;

        // Apply push slightly to the right (local X direction)
        Vector3 pushDir = transform.right + transform.up * 0.1f;
        bob.AddForce(pushDir.normalized * pushForce, ForceMode.Impulse);
    }

    public void ResetPendulum()
    {
        if (bob == null) return;

        isSwinging = false;
        bob.velocity = Vector3.zero;
        bob.angularVelocity = Vector3.zero;
        bob.transform.position = startPosition;
        bob.transform.rotation = startRotation;
    }
}
