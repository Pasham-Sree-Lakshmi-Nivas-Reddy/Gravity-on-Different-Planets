using UnityEngine;

[CreateAssetMenu(menuName = "Planet/Planet Data")]
public class PlanetData : ScriptableObject
{
    public string planetName;
    public float gravityValue;
    public Material skyboxMaterial;
    public Material groundMaterial;
}
