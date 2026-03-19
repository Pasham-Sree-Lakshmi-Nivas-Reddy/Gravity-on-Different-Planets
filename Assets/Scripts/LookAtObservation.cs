using UnityEngine;
using TMPro;

public class LookAtObservation : MonoBehaviour
{
    public float rayDistance = 5f;
    public TextMeshPro observationText;

    void Update()
    {
        if (observationText == null || Camera.main == null)
            return;

        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, rayDistance))
        {
            if (hit.collider.CompareTag("PhysicsObject"))
            {
                Rigidbody rb = hit.collider.GetComponent<Rigidbody>();

                float height = 0f;

                // Raycast downward from object center
                Ray downRay = new Ray(hit.collider.bounds.center, Vector3.down);
                RaycastHit groundHit;

                if (Physics.Raycast(downRay, out groundHit, 100f))
                {
                    height = groundHit.distance - hit.collider.bounds.extents.y;
                    height = Mathf.Max(0f, height); // avoid negative values
                }

                float gravity = PlanetManager.currentGravity;

                // ✅ SHOW TEXT
                observationText.gameObject.SetActive(true);

                // ✅ POSITION TEXT BETWEEN OBJECT AND CAMERA
                Vector3 objectCenter = hit.collider.bounds.center;
                Vector3 dirToCamera =
                    (Camera.main.transform.position - objectCenter).normalized;

                observationText.transform.position =
                    objectCenter + dirToCamera * 2f;

                // ✅ FACE CAMERA (NO INVERSION)
                observationText.transform.rotation =
                    Quaternion.LookRotation(dirToCamera);

                // ✅ FORCE INFO
                string forceText = "Forces:\n• Gravity";
                if (rb != null && rb.velocity.magnitude > 0.1f)
                    forceText += "\n• Surface Friction";

                observationText.text =
                    "Gravity: " + gravity + " m/s²\n" +
                    "Height: " + height.ToString("F2") + " m\n" +
                    forceText;

                return;
            }
        }

        // ❌ HIDE WHEN NOT LOOKING
        observationText.gameObject.SetActive(false);
    }
}
