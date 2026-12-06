using UnityEngine;
using System.Collections.Generic;

public class FractureManager : MonoBehaviour
{
    public float fractureThreshold = 10f; // Energy threshold for fracture
    public float energyTransferCoefficient = 0.9f; // Coefficient to transfer energy to fragments
    public float stiffness = 100f; // Stiffness of constraints
    public float angularEnergyFactor = 0.3f; // Factor for angular energy
    public float mass = 1f; // Mass of the object
    public Vector3 initialVelocity; // Initial velocity of the object
    public Vector3 initialAngularVelocity; // Initial angular velocity of the object

    private Vector3 centerOfMass;
    private Matrix4x4 inertiaTensor;

    private void Start()
    {
        CalculateInertiaTensor();
    }

    public void TriggerFracture()
    {
        // Calculate total kinetic energy
        float linearKineticEnergy = 0.5f * mass * initialVelocity.sqrMagnitude;
        float angularKineticEnergy = 0.5f * angularEnergyFactor * CalculateAngularKineticEnergy();

        float totalEnergy = linearKineticEnergy + angularKineticEnergy;
        Debug.Log($"Calculated Energy: {totalEnergy}, Threshold: {fractureThreshold}");

        // Trigger fracture if total energy exceeds the threshold
        if (totalEnergy >= fractureThreshold)
        {
            FractureObject(totalEnergy);
        }
    }

    private float CalculateAngularKineticEnergy()
    {
        Vector3 angularMomentum = inertiaTensor.MultiplyVector(initialAngularVelocity);
        return Vector3.Dot(initialAngularVelocity, angularMomentum);
    }

    private void CalculateInertiaTensor()
    {
        // Approximate the inertia tensor for a cube (assuming uniform density for simplicity)
        Vector3 size = transform.localScale;
        float massFactor = mass / 12f;

        inertiaTensor = new Matrix4x4();
        inertiaTensor.m00 = massFactor * (size.y * size.y + size.z * size.z); // Ixx
        inertiaTensor.m11 = massFactor * (size.x * size.x + size.z * size.z); // Iyy
        inertiaTensor.m22 = massFactor * (size.x * size.x + size.y * size.y); // Izz
    }

    private void FractureObject(float storedEnergy)
    {
        Debug.Log("Fracturing object...");

        List<Transform> fragments = new List<Transform>();
        foreach (Transform child in transform)
        {
            fragments.Add(child);
            child.parent = null; // Detach the fragment
            child.gameObject.SetActive(true); // Activate the fragment
        }

        foreach (Transform fragment in fragments)
        {
            RigidbodyFragment fragmentPhysics = fragment.GetComponent<RigidbodyFragment>();
            if (fragmentPhysics != null)
            {
                // Distribute linear and angular energy
                Vector3 linearImpulse = CalculateLinearImpulse(fragment.position, storedEnergy / fragments.Count);
                Vector3 angularImpulse = CalculateAngularImpulse(fragment.position, storedEnergy / fragments.Count);

                fragmentPhysics.ApplyImpulse(linearImpulse, angularImpulse);
                Debug.Log($"Fragment {fragment.name} received linear impulse {linearImpulse} and angular impulse {angularImpulse}");
            }
        }

        Destroy(gameObject); // Destroy the original object
        Debug.Log("Original object destroyed.");
    }

    private Vector3 CalculateLinearImpulse(Vector3 fragmentPosition, float redistributedEnergy)
    {
        float impulseMagnitude = Mathf.Sqrt(2 * redistributedEnergy / mass);
        Vector3 direction = (fragmentPosition - centerOfMass).normalized;
        return direction * impulseMagnitude;
    }

    private Vector3 CalculateAngularImpulse(Vector3 fragmentPosition, float redistributedEnergy)
    {
        Vector3 relativePosition = fragmentPosition - centerOfMass;
        float angularImpulseMagnitude = Mathf.Sqrt(2 * angularEnergyFactor * redistributedEnergy);
        Vector3 torqueAxis = Vector3.Cross(relativePosition, Vector3.up).normalized;
        return torqueAxis * angularImpulseMagnitude;
    }
}
