using System.Collections.Generic;
using UnityEngine;

public class NearestSafePoint : MonoBehaviour
{
    public List<GameObject> safePoints;

    GameObject FindNearestSafePoint()
    {
        GameObject nearest = null;
        float minDistance = Mathf.Infinity;

        foreach (GameObject point in safePoints)
        {
            float d = Vector3.Distance(point.transform.position, transform.position);
            if (d < minDistance)
            {
                minDistance = d;
                nearest = point;
            }
        }

        return nearest;
    }
}
