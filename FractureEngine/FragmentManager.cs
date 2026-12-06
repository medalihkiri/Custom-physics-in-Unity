using UnityEngine;
using System.Collections.Generic;

public class FragmentManager : MonoBehaviour
{
    public List<Transform> fragments; // Assign fragments in Unity Inspector

    public void EnableFragments()
    {
        foreach (var fragment in fragments)
        {
            if (fragment != null)
            {
                fragment.gameObject.SetActive(true); // Activate the fragment object
            }
        }
    }
}
