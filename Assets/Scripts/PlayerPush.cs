using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerPush : MonoBehaviour
{
    public float pushForce = 5f;

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody body = hit.collider.attachedRigidbody;

        // Only push dynamic rigidbodies
        if (body == null || body.isKinematic)
            return;

        // Don’t push objects below the player
        if (hit.moveDirection.y < -0.3f)
            return;

        // Apply push
        Vector3 pushDir = new Vector3(hit.moveDirection.x, 0, hit.moveDirection.z);
        body.AddForce(pushDir * pushForce, ForceMode.Impulse);
    }
}
