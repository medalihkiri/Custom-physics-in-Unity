using UnityEngine;

public class GroundCollision : MonoBehaviour
{
    public bool IsCollidingWith(CustomRigidbody customRigidbody)
    {
        Collider groundCollider = GetComponent<Collider>();
        Collider objectCollider = customRigidbody.GetComponent<Collider>();

        if (groundCollider == null || objectCollider == null) return false;

        return groundCollider.bounds.Intersects(objectCollider.bounds);
    }
}
