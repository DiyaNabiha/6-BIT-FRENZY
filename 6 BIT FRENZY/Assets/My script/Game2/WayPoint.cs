using UnityEngine;
using System.Collections.Generic;

public class WaypointNode : MonoBehaviour
{    public float minDistanceToReachWayPoint=10;
    public float nodeRadius = 1.0f;
    public Color nodeColor = Color.cyan;
    public float maxSpeed = 0f;
    public WaypointNode[] nextWaypointNodes;

    private void OnDrawGizmos()
    {
        Gizmos.color = nodeColor;
        Gizmos.DrawSphere(transform.position, nodeRadius);
        if(nextWaypointNodes !=null)
        {
            foreach(WaypointNode nextWaypointNodes in nextWaypointNodes)
            {
                if(nextWaypointNodes !=null)
                {
                    Gizmos.DrawLine(transform.position,nextWaypointNodes.transform.position);
                }
            }
        }
    }
}