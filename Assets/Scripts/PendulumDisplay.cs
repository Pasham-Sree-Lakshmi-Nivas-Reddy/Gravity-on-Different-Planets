using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class PendulumDisplay : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI formulaText;
    public TextMeshProUGUI detailsText;
    public Button startButton;
    public Button resetButton;

    [Header("Pendulum Reference")]
    public PendulumRope pendulumRope;

    void Start()
    {
        if (formulaText != null)
            formulaText.text = "Pendulum Formula:\nT = 2π√(L / g)";

        UpdateDetails();

        if (startButton != null)
            startButton.onClick.AddListener(StartPendulum);

        if (resetButton != null)
            resetButton.onClick.AddListener(ResetPendulum);
    }

    void StartPendulum()
    {
        if (pendulumRope != null)
            pendulumRope.StartSwing();

        UpdateDetails();
    }

    void ResetPendulum()
    {
        if (pendulumRope != null)
            pendulumRope.ResetPendulum();

        UpdateDetails("Pendulum reset. Ready to start again.");
    }

    void UpdateDetails(string extra = "")
    {
        float g = Mathf.Abs(Physics.gravity.y);
        float L = pendulumRope != null ? pendulumRope.ropeLength : 1f;
        float T = 2f * Mathf.PI * Mathf.Sqrt(L / g);

        if (detailsText != null)
        {
            detailsText.text =
                $"Length = {L:F2} m\n" +
                $"Gravity = {g:F2} m/s²\n" +
                $"Time Period ≈ {T:F2} s\n" +
                extra;
        }
    }
}
