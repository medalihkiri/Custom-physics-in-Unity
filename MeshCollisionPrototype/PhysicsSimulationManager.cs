using UnityEngine;
using System.Collections.Generic;

public class PhysicsSimulationManager : MonoBehaviour
{
    public List<CustomPhysicsBody> marbles;
    public float timeStep = 0.02f; // Customize this for substepping
    public int subSteps = 10; // Number of substeps for high-speed motion handling
    public List<MeshRenderer> meshRenderers; // Add mesh renderers for custom collision detection

    private void FixedUpdate()
    {
        float subTimeStep = timeStep / subSteps;
        for (int i = 0; i < subSteps; i++)
        {
            foreach (CustomPhysicsBody body in marbles)
            {
                body.Integrate(subTimeStep);
                HandleCollisions(body);
                HandleMarbleCollisions(body); // Added marble-to-marble collision handling
            }
        }
    }

    private void HandleCollisions(CustomPhysicsBody body)
    {
        foreach (MeshRenderer meshRenderer in meshRenderers)
        {
            MeshFilter meshFilter = meshRenderer.GetComponent<MeshFilter>();
            if (meshFilter == null) continue;

            Mesh mesh = meshFilter.sharedMesh;
            Transform meshTransform = meshRenderer.transform;

            // Iterate over mesh triangles
            Vector3[] vertices = mesh.vertices;
            int[] triangles = mesh.triangles;

            for (int i = 0; i < triangles.Length; i += 3)
            {
                Vector3 p0 = meshTransform.TransformPoint(vertices[triangles[i]]);
                Vector3 p1 = meshTransform.TransformPoint(vertices[triangles[i + 1]]);
                Vector3 p2 = meshTransform.TransformPoint(vertices[triangles[i + 2]]);

                // Find the closest point on the triangle to the marble
                Vector3 closestPoint = ClosestPointOnTriangle(body.transform.position, p0, p1, p2);
                Vector3 directionToMarble = body.transform.position - closestPoint;
                float distance = directionToMarble.magnitude;
                float marbleRadius = body.transform.localScale.x / 2;

                if (distance < marbleRadius)
                {
                    Vector3 normal = Vector3.Cross(p1 - p0, p2 - p0).normalized;
                    float penetrationDepth = marbleRadius - distance;

                    // Apply collision response
                    body.CorrectPosition(normal, penetrationDepth);
                    body.ApplyFrictionAndRestitution(normal, Vector3.Angle(normal, Vector3.up));

                    // Handle gravity down the slope
                    body.HandleSlopeAndGravity(normal);
                }
            }
        }
    }

    private void HandleMarbleCollisions(CustomPhysicsBody body)
    {
        // Check for collisions between marbles
        foreach (CustomPhysicsBody otherBody in marbles)
        {
            if (body == otherBody) continue; // Don't check collision with itself

            Vector3 direction = otherBody.transform.position - body.transform.position;
            float distance = direction.magnitude;
            float combinedRadius = (body.transform.localScale.x + otherBody.transform.localScale.x) / 2;

            // If the marbles are overlapping, resolve the collision
            if (distance < combinedRadius)
            {
                // Calculate the collision normal
                Vector3 collisionNormal = direction.normalized;
                float penetrationDepth = combinedRadius - distance;

                // Apply collision resolution
                body.CorrectPosition(collisionNormal, penetrationDepth);
                otherBody.CorrectPosition(-collisionNormal, penetrationDepth); // Push the other body out

                // Apply restitution to both marbles
                ResolveMarbleCollision(body, otherBody, collisionNormal);
            }
        }
    }

    private void ResolveMarbleCollision(CustomPhysicsBody body, CustomPhysicsBody otherBody, Vector3 normal)
    {
        // Calculate the relative velocity
        Vector3 relativeVelocity = body.velocity - otherBody.velocity;
        float velocityAlongNormal = Vector3.Dot(relativeVelocity, normal);

        // Only resolve collision if the marbles are moving towards each other
        if (velocityAlongNormal < 0)
        {
            // Calculate restitution (bounciness factor)
            float e = Mathf.Min(body.restitution, otherBody.restitution);

            // Calculate impulse scalar
            float impulse = -(1 + e) * velocityAlongNormal;
            impulse /= (1 / body.mass) + (1 / otherBody.mass);

            // Apply impulse to both marbles
            Vector3 impulseVector = impulse * normal;
            body.velocity += impulseVector / body.mass;
            otherBody.velocity -= impulseVector / otherBody.mass;
        }
    }

    private Vector3 ClosestPointOnTriangle(Vector3 point, Vector3 a, Vector3 b, Vector3 c)
    {
        // Compute vectors
        Vector3 ab = b - a;
        Vector3 ac = c - a;
        Vector3 ap = point - a;

        // Project point onto triangle plane
        float d1 = Vector3.Dot(ab, ap);
        float d2 = Vector3.Dot(ac, ap);
        if (d1 <= 0f && d2 <= 0f) return a;

        Vector3 bp = point - b;
        float d3 = Vector3.Dot(ab, bp);
        float d4 = Vector3.Dot(ac, bp);
        if (d3 >= 0f && d4 <= d3) return b;

        Vector3 cp = point - c;
        float d5 = Vector3.Dot(ab, cp);
        float d6 = Vector3.Dot(ac, cp);
        if (d6 >= 0f && d5 <= d6) return c;

        float vc = d1 * d4 - d3 * d2;
        if (vc <= 0f && d1 >= 0f && d3 <= 0f) return a + ab * (d1 / (d1 - d3));

        float vb = d5 * d2 - d1 * d6;
        if (vb <= 0f && d2 >= 0f && d6 <= 0f) return a + ac * (d2 / (d2 - d6));

        float va = d3 * d6 - d5 * d4;
        if (va <= 0f && (d4 - d3) >= 0f && (d5 - d6) >= 0f)
            return b + (c - b) * ((d4 - d3) / ((d4 - d3) + (d5 - d6)));

        float denom = 1f / (va + vb + vc);
        float v = vb * denom;
        float w = vc * denom;
        return a + ab * v + ac * w;
    }
}
