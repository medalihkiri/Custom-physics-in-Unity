using UnityEngine;

public class RigidbodyFragment : MonoBehaviour
{
    public Vector3 velocity;
    public Vector3 angularVelocity;
    public Vector3 acceleration;
    public float mass = 1f;
    public bool isStatic = false;
    public float groundHeight = 0f; // Ground plane Y position
    public float restitution = 0.5f; // Coefficient of restitution (bounciness)

    public void ApplyImpulse(Vector3 linearImpulse, Vector3 angularImpulse)
    {
        velocity = linearImpulse / mass; // Convert impulse to velocity
        angularVelocity = angularImpulse / mass; // Convert impulse to angular velocity
    }

    void Update()
    {
        if (!isStatic)
        {
            ApplyGravity();
            UpdatePosition(Time.deltaTime);
            UpdateRotation(Time.deltaTime);
            CheckGroundCollision();
        }
    }

    public void ApplyGravity()
    {
        acceleration = new Vector3(0, -9.81f, 0); // Gravity constant
        velocity += acceleration * Time.deltaTime;
    }

    public void UpdatePosition(float deltaTime)
    {
        transform.position += velocity * deltaTime;
    }

    public void UpdateRotation(float deltaTime)
    {
        // Apply angular velocity for spinning effect
        transform.Rotate(angularVelocity * Mathf.Rad2Deg * deltaTime);
    }

    private void CheckGroundCollision()
    {
        if (transform.position.y <= groundHeight)
        {
            // Prevent fragment from sinking into the ground
            transform.position = new Vector3(transform.position.x, groundHeight, transform.position.z);

            // Apply bouncing with coefficient of restitution (bounciness)
            velocity = new Vector3(velocity.x * restitution, velocity.y * -restitution, velocity.z * restitution);
            angularVelocity *= restitution; // Dampen angular velocity for realistic bounce

            HandleCollision();
        }
    }

    private void HandleCollision()
    {
        if (velocity.magnitude < 0.1f && angularVelocity.magnitude < 0.1f)
        {
            velocity = Vector3.zero;
            angularVelocity = Vector3.zero;
            isStatic = true; // Stop fragment if motion is too slow
        }
    }
}
