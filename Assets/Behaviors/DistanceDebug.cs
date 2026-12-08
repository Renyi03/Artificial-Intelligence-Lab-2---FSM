using UnityEngine;

public class DistanceDebug : MonoBehaviour
{
    public Transform treasure;

    void Update()
    {
        if (treasure != null)
            Debug.Log("Police to treasure: " + Vector3.Distance(transform.position, treasure.position));
    }
}