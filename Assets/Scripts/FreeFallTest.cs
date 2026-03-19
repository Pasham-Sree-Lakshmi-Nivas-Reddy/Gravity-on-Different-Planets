using UnityEngine;

public class FreeFallTest : MonoBehaviour
{
    private Rigidbody rb;
    private bool isFalling = false;
    private float startTime;
    private float endTime;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Press space to start drop
        if (Input.GetKeyDown(KeyCode.Space) && !isFalling)
        {
            isFalling = true;
            startTime = Time.time;
            rb.useGravity = true;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (isFalling && collision.gameObject.CompareTag("Ground"))
        {
            endTime = Time.time;
            float fallTime = endTime - startTime;
            Debug.Log(gameObject.name + " Fall Time: " + fallTime.ToString("F2") + " seconds");
            isFalling = false;
        }
    }
}
