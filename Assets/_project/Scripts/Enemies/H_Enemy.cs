using UnityEngine;
using UnityEngine.AI;

public class H_Enemy : MonoBehaviour
{
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private float sightRange = 8f;
    [SerializeField] private float loseRange = 12f;

    private NavMeshAgent agent;
    private Transform player;
    private H_PlayerCarry carry;
    private bool chasing;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Start()
    {
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            carry = player.GetComponent<H_PlayerCarry>();
        }
        GoToRandomPoint();
    }

    public void Setup(Transform[] points, float speed)
    {
        patrolPoints = points;
        agent.speed = speed;
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);
        bool wants = carry == null || carry.IsCarrying();

        if (!chasing && wants && distance < sightRange)
            chasing = true;

        if (chasing && (!wants || distance > loseRange))
        {
            chasing = false;
            GoToRandomPoint();
        }

        if (chasing)
            agent.SetDestination(player.position);
        else if (Arrived())
            GoToRandomPoint();
    }

    void GoToRandomPoint()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;
        int i = Random.Range(0, patrolPoints.Length);
        agent.SetDestination(patrolPoints[i].position);
    }

    bool Arrived()
    {
        return !agent.pathPending && agent.remainingDistance < 0.5f;
    }
}