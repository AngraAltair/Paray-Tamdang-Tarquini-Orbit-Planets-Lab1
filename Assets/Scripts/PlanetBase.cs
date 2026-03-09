using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public abstract class PlanetBase : MonoBehaviour
{
    [Header("Planet Properties")]
    public float mass = 1f;
    public float radius = 1f;


    protected readonly List<Moon> moons = new List<Moon>();


    public virtual void AddMoon(Moon m)
    {
        if (m == null) return;
        if (!moons.Contains(m))
        {
            moons.Add(m);
            m.Initialize(this);
        }
    }


    public Vector3 CalculateGravitationalForce(Vector3 point)
    {
        Vector3 direction = transform.position - point;
        float distanceSqr = direction.sqrMagnitude;
        if (distanceSqr <= 0f) return Vector3.zero;
        float forceMagnitude = mass / distanceSqr;
        return direction.normalized * forceMagnitude;
    }


    protected virtual void Update()
    {
        foreach (var moon in moons)
        {
            moon.ApplyGravity();
        }
    }

}
