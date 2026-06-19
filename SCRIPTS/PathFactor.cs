using UnityEngine;

public static class PathFactory
{
   
    public static Vector3[] CreatePathPositions(Transform[] pathWaypoints)
    {
        if (pathWaypoints == null || pathWaypoints.Length == 0)
        {
            Debug.LogError("PathFactory: Received empty or null waypoint references!");
            return new Vector3[0];
        }

        Vector3[] dynamicPath = new Vector3[pathWaypoints.Length];

        for (int i = 0; i < pathWaypoints.Length; i++)
        {
            if (pathWaypoints[i] != null)
            {
                dynamicPath[i] = pathWaypoints[i].position;
            }
            else
            {
                Debug.LogWarning($"PathFactory: Waypoint index {i} is unassigned in the scene hierarchy!");
                dynamicPath[i] = Vector3.zero;
            }
        }

        return dynamicPath;
    }
}