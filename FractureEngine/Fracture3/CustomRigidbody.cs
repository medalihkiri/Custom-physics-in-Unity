using UnityEngine;

public class CustomRigidbody : MonoBehaviour
{
    public Vector3 velocity;
    public Vector3 acceleration;
    public float mass = 1f;
    public bool isStatic = false;
    public float groundHeight = 0f; // Y-position of the ground

    void Update()
    {
        if (!isStatic)
        {
            ApplyGravity();
            UpdatePosition(Time.deltaTime);
            CheckGroundCollision();
        }
    }

    public void ApplyGravity()
    {
        acceleration = new Vector3(0, -9.81f, 0);
        velocity += acceleration * Time.deltaTime;
    }

    public void UpdatePosition(float deltaTime)
    {
        transform.position += velocity * deltaTime;
    }

    private void CheckGroundCollision()
    {
        // If the object's position intersects with the ground height
        if (transform.position.y <= groundHeight)
        {
            // Adjust position to prevent sinking
            transform.position = new Vector3(transform.position.x, groundHeight, transform.position.z);

            // Trigger collision response
            HandleCollision();
        }
    }

    private void HandleCollision()
    {
        FractureManager fractureManager = GetComponent<FractureManager>();
        if (fractureManager != null)
        {
            fractureManager.TriggerFracture();
        }

        // Stop motion
        velocity = Vector3.zero;
        acceleration = Vector3.zero;
        isStatic = true;
    }
}
