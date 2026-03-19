using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ProjectileDisplay : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI formulaText;
    public TextMeshProUGUI detailsText;
    public Button launchButton;

    [Header("Projectile Settings")]
    public Rigidbody projectilePrefab;
    public Transform launchPoint;
    public float launchForce = 30f; // treated as initial speed (m/s) when assigning velocity directly
    public float angle = 45f;

    private Rigidbody currentProjectile;

    void Start()
    {
        // Set initial text
        if (formulaText != null)
            formulaText.text = "Projectile Formula: R = (v² * sin(2θ)) / g";

        if (detailsText != null)
            detailsText.text = "Press LAUNCH to start experiment.";

        // Add button listener
        if (launchButton != null)
            launchButton.onClick.AddListener(LaunchProjectile);
    }

    void LaunchProjectile()
    {
        if (projectilePrefab == null || launchPoint == null) return;

        if (currentProjectile != null)
            Destroy(currentProjectile.gameObject);

        // Use launchPoint.forward as the base (forward) direction and tilt it up by `angle`
        Vector3 baseForward = launchPoint.forward.normalized;
        Vector3 rightAxis = launchPoint.right.normalized; // local right in world space
        Quaternion tilt = Quaternion.AngleAxis(angle, rightAxis); // pitch up by `angle`
        Vector3 direction = (tilt * baseForward).normalized;

        // Spawn slightly in front to avoid immediate collisions
        Vector3 spawnPos = launchPoint.position + direction * 0.5f;
        Quaternion spawnRot = Quaternion.LookRotation(direction, Vector3.up);

        currentProjectile = Instantiate(projectilePrefab, spawnPos, spawnRot);

        // Ensure Rigidbody is ready for physics    3
        currentProjectile.isKinematic = false;
        currentProjectile.useGravity = true;

        // Apply immediate velocity (treat launchForce as initial speed). This avoids mass-dependent Impulse issues.
        currentProjectile.velocity = direction * launchForce;

        // Display calculated data (use launchForce as speed for the formula)
        float g = Mathf.Abs(Physics.gravity.y);
        float launchSpeed = launchForce;
        float range = (Mathf.Pow(launchSpeed, 2) * Mathf.Sin(2 * Mathf.Deg2Rad * angle)) / g;

        if (detailsText != null)
            detailsText.text = $"Speed: {launchSpeed} m/s\nAngle: {angle}°\nGravity: {g} m/s²\nRange ≈ {range:F1} m";
    }
}
