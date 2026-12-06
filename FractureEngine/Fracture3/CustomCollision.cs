using UnityEngine;

public class CustomCollision : MonoBehaviour
{
    public bool CheckCollision(MeshFilter otherMesh)
    {
        // Basic AABB-based collision detection
        Bounds bounds1 = GetComponent<MeshFilter>().mesh.bounds;
        Bounds bounds2 = otherMesh.mesh.bounds;

        bounds1.center = transform.position;
        bounds2.center = otherMesh.transform.position;

        return bounds1.Intersects(bounds2);
    }
}
