using UnityEngine;


public class MoonMovementManager : MonoBehaviour
{
    [Header("Spawn Settings")]
    [Tooltip("Prefab used for each moon.  Should have a Sphere + Rigidbody + Moon script.")]
    public GameObject moonPrefab;

    [Tooltip("List of planets that should receive moons when the scene starts.")]
    public PlanetBase[] planets;

    [Tooltip("Base number of moons to spawn around each planet.")]
    public int baseMoonsPerPlanet = 1;


    public bool applyExtraMoonRules = true;

    private void Start()
    {
        if (moonPrefab == null)
        {
            Debug.LogError("MoonMovementManager requires a moonPrefab.");
            return;
        }

        int totalSpawned = 0;

        foreach (var planet in planets)
        {
            if (planet == null)
                continue;

            int count = baseMoonsPerPlanet;

            if (applyExtraMoonRules)
            {
                if (totalSpawned > 250)
                    count += 15;
                else if (totalSpawned > 200)
                    count += 10;
                else if (totalSpawned > 100)
                    count += 5;
            }

            SpawnMoonsAroundPlanet(planet, count);
            totalSpawned += count;
        }
    }

    private void SpawnMoonsAroundPlanet(PlanetBase planet, int num)
    {
        for (int i = 0; i < num; i++)
        {

            float spawnRadius = planet.radius + 0.5f + Random.Range(0f, 0.5f);
            Vector3 offset = Random.onUnitSphere * spawnRadius;
            Vector3 startPos = planet.transform.position + offset;

            GameObject moonGO = Instantiate(moonPrefab, startPos, Quaternion.identity, transform);
            Moon moon = moonGO.GetComponent<Moon>();
            if (moon != null)
            {
                Vector3 tangent = Vector3.Cross(offset.normalized, Vector3.up);
                float speed = Mathf.Sqrt(planet.mass / offset.magnitude);
                speed *= 1f + Random.Range(-0.05f, 0.05f);
                moon.initialVelocity = tangent * speed;
                planet.AddMoon(moon);
            }
        }
    }
}