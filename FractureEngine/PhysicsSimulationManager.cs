using System.Collections.Generic;
using UnityEngine;

public class PhysicsSimulationManager : MonoBehaviour
{
    public List<CustomPhysicsBody> marbles;
    public float timeStep = 0.02f;
    public int subSteps = 10;

    private void FixedUpdate()
    {
        float subTimeStep = timeStep / subSteps;
        for (int i = 0; i < subSteps; i++)
        {
            for (int j = marbles.Count - 1; j >= 0; j--)
            {
                if (marbles[j] == null) // Check if the marble is destroyed
                {
                    marbles.RemoveAt(j); // Remove destroyed fragment from list
                    continue;
                }

                marbles[j].Integrate(subTimeStep); // Integrate position, check for ground collisions, etc.
                HandleMarbleCollisions(marbles[j]); // Check marble-to-marble collisions
            }
        }
    }

    // Add a new marble (or fragment) to the simulation
    public void AddMarble(CustomPhysicsBody marble)
    {
        if (marble != null && !marbleExists(marble)) // Only add if it's not already in the list
        {
            marbles.Add(marble); // Add the fragment (new marble) to the list
        }
    }

    // Check if marble already exists in the simulation
    public bool marbleExists(CustomPhysicsBody marble)
    {
        return marbles.Contains(marble);
    }

    private void HandleMarbleCollisions(CustomPhysicsBody body)
    {
        foreach (CustomPhysicsBody otherBody in marbles)
        {
            if (body == otherBody || body.fractured || otherBody.fractured) continue;

            Vector3 direction = otherBody.transform.position - body.transform.position;
            float distance = direction.magnitude;
            float combinedRadius = (body.transform.localScale.x + otherBody.transform.localScale.x) / 2;

            if (distance < combinedRadius)
            {
                Vector3 collisionNormal = direction.normalized;
                float penetrationDepth = combinedRadius - distance;

                body.CorrectPosition(collisionNormal, penetrationDepth);
                otherBody.CorrectPosition(-collisionNormal, penetrationDepth);

                float collisionImpulse = ResolveCollision(body, otherBody, collisionNormal);
                body.CheckForFracture();
                otherBody.CheckForFracture();
            }
        }
    }

    private float ResolveCollision(CustomPhysicsBody body, CustomPhysicsBody otherBody, Vector3 normal)
    {
        Vector3 relativeVelocity = body.velocity - otherBody.velocity;
        float velocityAlongNormal = Vector3.Dot(relativeVelocity, normal);

        if (velocityAlongNormal < 0)
        {
            float e = Mathf.Min(body.restitution, otherBody.restitution);
            float impulse = -(1 + e) * velocityAlongNormal;
            impulse /= (1 / body.mass) + (1 / otherBody.mass);

            Vector3 impulseVector = impulse * normal;
            body.velocity += impulseVector / body.mass;
            otherBody.velocity -= impulseVector / otherBody.mass;

            return Mathf.Abs(impulse);
        }
        return 0;
    }
}
