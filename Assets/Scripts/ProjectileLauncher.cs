using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ProjectileLauncher : MonoBehaviour
{
    [Header("Projectile Settings")]
    public GameObject projectilePrefab;
    public Transform launchPoint;
    public float baseLaunchSpeed = 15f; // Base speed for Earth
    public float angle = 15f; // Default angle for non-Earth planets

    [Header("UI Elements")]
    public TextMeshProUGUI formulaText;
    public TextMeshProUGUI detailsText;
    public Button launchButton;
    public Button resetButton;

    private GameObject currentProjectile;
    private Rigidbody rb;
    private bool launched = false;

    void Start()
    {
        // Show initial text on panel
        if (formulaText != null)
            formulaText.text = "Projectile Formula:\nR = (v² * sin(2θ)) / g";

        if (detailsText != null)
            detailsText.text = "Click LAUNCH to start the experiment.";

        // Hook up button listeners
        if (launchButton != null)
            launchButton.onClick.AddListener(LaunchProjectile);
        if (resetButton != null)
            resetButton.onClick.AddListener(ResetProjectile);
    }

    void LaunchProjectile()
    {
        if (projectilePrefab == null || launchPoint == null) return;

        // Destroy any existing projectile
        if (currentProjectile != null)
            Destroy(currentProjectile);

        // Use 30° on Earth, otherwise use configured angle
        float launchAngle = PlanetManager.currentPlanet == "Earth" ? 30f : angle;

        // Calculate direction and apply tilt
        Vector3 baseDir = -launchPoint.forward.normalized;
        Vector3 localRight = launchPoint.TransformDirection(Vector3.right).normalized;
        Quaternion tilt = Quaternion.AngleAxis(launchAngle, localRight);
        Vector3 launchDir = (tilt * baseDir).normalized;

        // Adjust speed by gravity so the behavior looks natural
        float currentG = PlanetManager.currentGravity;
        const float earthG = 9.8f;
        float launchSpeed = baseLaunchSpeed * Mathf.Sqrt(currentG / earthG);

        // Spawn projectile a little forward
        Vector3 spawnPos = launchPoint.position + launchDir * 0.5f;
        Quaternion spawnRot = Quaternion.LookRotation(launchDir, Vector3.up);
        currentProjectile = Instantiate(projectilePrefab, spawnPos, spawnRot);

        rb = currentProjectile.GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("❌ No Rigidbody on projectile prefab!");
            return;
        }

        // Launch the projectile
        rb.velocity = launchDir * launchSpeed;
        launched = true;

        // Debug info
        Debug.Log($"✅ Launched projectile on {PlanetManager.currentPlanet} " +
                  $"(g={currentG}) at {launchAngle}° with speed={launchSpeed:F2}");

        // Update display
        float range = (Mathf.Pow(launchSpeed, 2) * Mathf.Sin(2 * Mathf.Deg2Rad * launchAngle)) / currentG;
        if (detailsText != null)
            detailsText.text = $"Planet: {PlanetManager.currentPlanet}\n" +
                               $"Gravity: {currentG:F2} m/s²\n" +
                               $"Launch Speed: {launchSpeed:F2}\n" +
                               $"Angle: {launchAngle:F1}°\n" +
                               $"Predicted Range: {range:F1} m";
    }

    public void ResetProjectile()
    {
        if (currentProjectile != null)
            Destroy(currentProjectile);

        if (detailsText != null)
            detailsText.text = "Click LAUNCH to start the experiment.";

        launched = false;
    }
}
