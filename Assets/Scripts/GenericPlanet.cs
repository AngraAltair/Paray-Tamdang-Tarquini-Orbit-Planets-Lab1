using UnityEngine;

public class GenericPlanet : PlanetBase
{
    [Header("Optional Orbit Debug")]
    public bool drawOrbitGizmo = true;
    public float orbitDisplayRadius = 5f;

    void Awake() { }

    private void OnDrawGizmosSelected()
    {
        if (drawOrbitGizmo)
        {
            Gizmos.color = Color.gray;
            Gizmos.DrawWireSphere(transform.position, orbitDisplayRadius);
        }
    }
}