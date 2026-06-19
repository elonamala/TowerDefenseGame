using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyManager : MonoBehaviour
{
    private NavMeshAgent agent;
    private Vector3[] targetWaypoints;
    private int currentWaypointIndex = 0;
    private bool isPathInitialized = false;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.baseOffset = 0f;
    }

    public void InitializePath(Transform[] rawWaypoints)
    {
        targetWaypoints = PathFactory.CreatePathPositions(rawWaypoints);

        if (targetWaypoints != null && targetWaypoints.Length > 0)
        {
            currentWaypointIndex = 0;
            isPathInitialized = true;
            agent.SetDestination(targetWaypoints[currentWaypointIndex]);
        }
    }

    void Update()
    {
        if (!isPathInitialized || agent == null || !agent.isOnNavMesh)
            return;

        agent.isStopped = false;

       
        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            AdvanceToNextWaypoint();
        }
    }

    private void AdvanceToNextWaypoint()
    {
        currentWaypointIndex++;

        if (currentWaypointIndex < targetWaypoints.Length)
        {
            agent.SetDestination(targetWaypoints[currentWaypointIndex]);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}