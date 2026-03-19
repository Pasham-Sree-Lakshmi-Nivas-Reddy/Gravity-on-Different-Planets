using UnityEngine;

public class PendulumKick : MonoBehaviour
{
    void Start()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.AddForce(Vector3.left * 2f, ForceMode.Impulse);
    }
}
