using UnityEngine;
using UnityEngine.SceneManagement;

public class PlanetManager : MonoBehaviour
{
    public static string currentPlanet = "Earth";
    public static float currentGravity = 9.8f;

    void Awake()
    {
        string scene = SceneManager.GetActiveScene().name;

        switch (scene)
        {
            case "EarthScene":
                currentPlanet = "Earth";
                currentGravity = 9.8f;
                break;
            case "MoonScene":
                currentPlanet = "Moon";
                currentGravity = 1.6f;
                break;
            case "MarsScene":
                currentPlanet = "Mars";
                currentGravity = 3.7f;
                break;
            default:
                currentPlanet = "Earth";
                currentGravity = 9.8f;
                break;
        }

        // apply to Unity’s physics system so all rigidbodies feel it
        Physics.gravity = new Vector3(0, -currentGravity, 0);

        Debug.Log($"[PlanetManager] {currentPlanet} gravity set to {currentGravity}");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
            SceneManager.LoadScene("EarthScene");
        if (Input.GetKeyDown(KeyCode.Alpha2))
            SceneManager.LoadScene("MoonScene");
        if (Input.GetKeyDown(KeyCode.Alpha3))
            SceneManager.LoadScene("MarsScene");
    }
}
