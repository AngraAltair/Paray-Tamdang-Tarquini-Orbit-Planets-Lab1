using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Moon : MonoBehaviour
{
    public float mass = 0.1f;
    public Vector3 initialVelocity;

    private PlanetBase parentPlanet;
    private Rigidbody rb;

    public void Initialize(PlanetBase planet)
    {
        parentPlanet = planet;
        rb = GetComponent<Rigidbody>();
        rb.mass = mass;
        rb.useGravity = false;

        if (initialVelocity == Vector3.zero && parentPlanet != null)
        {
            Vector3 toPlanet = parentPlanet.transform.position - transform.position;
            float distance = toPlanet.magnitude;
            Vector3 tangent = Vector3.Cross(toPlanet.normalized, Vector3.up);
            initialVelocity = tangent * Mathf.Sqrt(parentPlanet.mass / Mathf.Max(distance, 0.0001f));
        }

        rb.velocity = initialVelocity;
    }

    public void ApplyGravity()
    {
        if (parentPlanet == null || rb == null) return;
        Vector3 force = parentPlanet.CalculateGravitationalForce(transform.position) * mass;
        rb.AddForce(force, ForceMode.Force);
    }

    private void FixedUpdate()
    {
        if (parentPlanet == null || rb == null) return;
        Vector3 toPlanet = parentPlanet.transform.position - transform.position;
        float distance = toPlanet.magnitude;
        ApplyGravity();
        float idealSpeed = Mathf.Sqrt(parentPlanet.mass / Mathf.Max(distance, 0.0001f));
        Vector3 desiredVel = Vector3.Cross(toPlanet.normalized, Vector3.up) * idealSpeed;
        Vector3 velDiff = desiredVel - rb.velocity;
        rb.AddForce(velDiff * mass, ForceMode.Acceleration);
        if (distance < parentPlanet.radius + 0.1f)
        {
            Vector3 correction = toPlanet.normalized * (parentPlanet.radius + 0.1f - distance);
            rb.MovePosition(rb.position - correction);
            rb.velocity = Vector3.Lerp(rb.velocity, desiredVel, 0.5f);
        }
    }
}