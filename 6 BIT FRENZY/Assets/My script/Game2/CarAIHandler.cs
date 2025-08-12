using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class CarAIHandler : MonoBehaviour
{
    public enum AIMode { followPlayer, followWaypoints };
    [Header("AI Settings")]
    public AIMode aiMode;
    public float maxspeed=16;
    public bool isAvoidingCar=true;
    [Range(0.0f , 1.0f)]
    public float skillLevel =1.0f;

    Transform targetTransform = null;
    private CarController carController;
    private Vector3 targetPosition = Vector3.zero;
    float orignalMaximumSpeed=0;
    Vector2 avoidanceVectorLerpe= Vector3.zero;

    WaypointNode[] allWaypoints;
    WaypointNode currentWaypoint = null;
    WaypointNode previousWaypoint=null;

    PolygonCollider2D polygonCollider2D;
    int currentWaypointIndex = 0; // NEW: Track which waypoint we’re on

    void Awake()
    {
        carController = GetComponent<CarController>();
        allWaypoints = FindObjectsOfType<WaypointNode>()
                        .OrderBy(wp => wp.name) // Ensures consistent order by name in hierarchy
                        .ToArray();
        polygonCollider2D = GetComponentInChildren<PolygonCollider2D>();
        orignalMaximumSpeed=maxspeed;
    }
    void Start()
    {
        SetMaxSpeedBaseONskillLevel(maxspeed);
    }

    void FixedUpdate()
    {
        Vector2 inputVector = Vector2.zero;

        switch (aiMode)
        {
            case AIMode.followPlayer:
                FollowPlayer();
                break;
            case AIMode.followWaypoints:
                FollowWaypoints();
                break;
        }

        inputVector.x = TurnTowardTarget();
        inputVector.y = ApplyThrottleOrBrake(inputVector.x);
        carController.SetInputVector(inputVector);
    }

    void FollowPlayer()
    {
        if (targetTransform == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player1");
            if (player != null)
            {
                targetTransform = player.transform;
            }
        }

        if (targetTransform != null)
        {
            targetPosition = targetTransform.position;
        }
    }

    void FollowWaypoints()
    {
        if (allWaypoints.Length == 0)
            return;

        // If we don’t have a current waypoint, start from the closest
        if (currentWaypoint == null)

        {
            currentWaypointIndex = FindClosestWaypointIndex();
            previousWaypoint=currentWaypoint;
            currentWaypoint = allWaypoints[currentWaypointIndex];
        }

        targetPosition = currentWaypoint.transform.position;

        float distanceToWaypoint = Vector3.Distance(transform.position, targetPosition);

        if(distanceToWaypoint > 20)
        {
             Vector3 nearestPointOnTheWayPoint = FindNearsPointOnLine(previousWaypoint.transform.position,
             currentWaypoint.transform.position,transform.position);
             float segments=distanceToWaypoint/20.0f;
             targetPosition =(targetPosition +  nearestPointOnTheWayPoint* segments)/(segments +1);
             Debug.DrawLine(transform.position,targetPosition,Color.cyan);
        }
        if (distanceToWaypoint <= currentWaypoint.minDistanceToReachWayPoint)
        {
            if (currentWaypoint.maxSpeed > 0)
            {
                SetMaxSpeedBaseONskillLevel(currentWaypoint.maxSpeed);
            }
            else 
            {
                SetMaxSpeedBaseONskillLevel(1000);
            }
               previousWaypoint = currentWaypoint;
            // Move to the next waypoint in the array
            currentWaypointIndex++;
            if (currentWaypointIndex >= allWaypoints.Length)
            {
                currentWaypointIndex = 0; // Loop back to start
            }
            currentWaypoint = allWaypoints[currentWaypointIndex];
         
        }
    }

    int FindClosestWaypointIndex()
    {
        int closestIndex = 0;
        float closestDistance = Mathf.Infinity;

        for (int i = 0; i < allWaypoints.Length; i++)
        {
            float dist = Vector3.Distance(transform.position, allWaypoints[i].transform.position);
            if (dist < closestDistance)
            {
                closestDistance = dist;
                closestIndex = i;
            }
        }
        return closestIndex;
    }

    float TurnTowardTarget()
    {
        Vector2 vectorToTarget = targetPosition - transform.position;
        vectorToTarget.Normalize();

        float angleToTarget = Vector2.SignedAngle(transform.up, vectorToTarget);
        angleToTarget *= -1;

        float steerAmount = angleToTarget / 45.0f;
        steerAmount = Mathf.Clamp(steerAmount, -1.0f, 1.0f);
        return steerAmount;
    }

    float ApplyThrottleOrBrake(float inputX)
    {
        if(carController.GetVelocityMagnitude()>maxspeed)
        {
            return 0;
        }
        float reduceSpeedDueToCorning =Mathf.Abs(inputX)/1.0f;
        return  1.05f- reduceSpeedDueToCorning*skillLevel;
    }

      void SetMaxSpeedBaseONskillLevel(float newSpeed)
      {
        maxspeed =Mathf.Clamp(newSpeed,0, orignalMaximumSpeed);
        float skillbasedMaximumSpeed =Mathf.Clamp(skillLevel,0.3f,1.0f);
        maxspeed=maxspeed*skillbasedMaximumSpeed;
      }
     Vector2 FindNearsPointOnLine(Vector2 lineStartposition,Vector2 lineEndPosition , Vector2 point)
     {
        Vector2 lineHeadingVector = (lineEndPosition - lineStartposition);

        float maxDistance = lineHeadingVector.magnitude;
        lineHeadingVector.Normalize();

        Vector2 lineVectorStarToPoint= point - lineStartposition;
        float dotProduct = Vector2.Dot(lineVectorStarToPoint,lineHeadingVector);
        dotProduct = Mathf.Clamp(dotProduct,0f,maxDistance);
        return lineStartposition+lineHeadingVector * dotProduct; 
     }
    // bool isCarsInFrontofAICar(out Vector3 position,out Vector3 otherCarRightVector)
     //{
        //  polygonCollider2D.enabled= false;
          //RayCastHit2D raycasthit2D = Physiscs.CircleCast(transform.position+transform.up*0.5f,1.2f,transform.up,12,1<<LayerMask.NameToLayer("Car"));
          //polygonCollider2D.enabled=true;
     //}
     
     
}
