using UnityEngine;

public class CustomPhysicsBody : MonoBehaviour
{
    public Vector3 velocity;
    public float mass = 1.0f;
    public float restitution = 0.8f; // Bounciness factor
    public float staticFriction = 0.5f;
    public float dynamicFriction = 0.3f;
    private Vector3 previousPosition;

    private void Start()
    {
        previousPosition = transform.position;
    }

    public void Integrate(float deltaTime)
    {
        // Update position based on current velocity and gravity
        Vector3 acceleration = Physics.gravity; // Adjust if you want custom gravity
        velocity += acceleration * deltaTime;
        previousPosition = transform.position;
        transform.position += velocity * deltaTime;
    }

    public void CorrectPosition(Vector3 contactNormal, float penetrationDepth)
    {
        // Push the body out of the surface to resolve collision
        transform.position += contactNormal * penetrationDepth;

        // Reflect velocity using the contact normal and restitution
        velocity = Vector3.Reflect(velocity, contactNormal) * restitution;
    }

    public void ApplyFrictionAndRestitution(Vector3 contactNormal, float slopeAngle)
    {
        // Calculate tangential velocity (component parallel to the surface)
        Vector3 tangentVelocity = velocity - Vector3.Dot(velocity, contactNormal) * contactNormal;

        // Apply friction based on the magnitude of the tangential velocity and slope angle
        float frictionFactor = Mathf.Lerp(staticFriction, dynamicFriction, slopeAngle / 90f);

        if (tangentVelocity.magnitude > 0.001f)
        {
            Vector3 frictionForce = -tangentVelocity.normalized * frictionFactor;

            // Adjust velocity with friction force
            velocity += frictionForce;

            // Stop completely if friction causes the velocity to be very small
            if (Vector3.Dot(velocity, tangentVelocity) < 0)
            {
                velocity = Vector3.zero;
            }
        }
    }

    public void HandleSlopeAndGravity(Vector3 surfaceNormal)
    {
        // Calculate the angle between the surface normal and the up direction
        float angle = Vector3.Angle(surfaceNormal, Vector3.up);

        // If the surface is sloped, gravity will have a component that pulls the ball down the slope
        Vector3 gravityDirection = Physics.gravity.normalized; // Use the default gravity direction
        float gravityMagnitude = Physics.gravity.magnitude; // Gravitational acceleration
        Vector3 gravityForce = gravityDirection * gravityMagnitude;

        // Calculate the component of gravity that pulls the ball down the slope
        float slopeGravityComponent = Vector3.Dot(gravityForce, surfaceNormal);

        // Apply gravity down the slope
        velocity += surfaceNormal * slopeGravityComponent * Time.deltaTime;
    }
}
