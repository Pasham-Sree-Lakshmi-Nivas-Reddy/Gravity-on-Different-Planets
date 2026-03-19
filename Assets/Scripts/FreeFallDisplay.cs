using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class FreeFallDisplay : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI formulaText;
    public TextMeshProUGUI detailsText;
    public Button resetButton;

    [Header("Experiment Data")]
    public float height = 2.5f;
    public float gravity = 9.81f;
    public float timeTaken;
    public float mass = 1f;
    public Rigidbody fallingObject;
    private Vector3 startPos;

    void Start()
    {
        if (fallingObject != null)
            startPos = fallingObject.transform.position;

        UpdateText();

        resetButton.onClick.AddListener(ResetExperiment);
    }

    void UpdateText()
    {
        float force = mass * gravity;
        timeTaken = Mathf.Sqrt((2 * height) / gravity);

        formulaText.text = "Formula:  h = ½ × g × t²";
        detailsText.text =
            $"Height: {height:F2} m\n" +
            $"Gravity: {gravity:F2} m/s²\n" +
            $"Time Taken: {timeTaken:F2} s\n" +
            $"Force: {force:F2} N";
    }

    public void ResetExperiment()
    {
        if (fallingObject != null)
        {
            fallingObject.velocity = Vector3.zero;
            fallingObject.angularVelocity = Vector3.zero;
            fallingObject.transform.position = startPos;
        }

        UpdateText();
        Debug.Log("Free Fall experiment reset.");
    }
}
