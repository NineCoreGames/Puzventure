using UnityEngine;
using UnityEngine.AI;

public class N_Enemy : MonoBehaviour
{
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private float sightRange = 8f;
    [SerializeField] private float loseRange = 12f;

    private NavMeshAgent agent;
    private Transform player;
    private N_PlayerCarry carry;
    private bool chasing;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
        carry = player.GetComponent<N_PlayerCarry>();
        GoToRandomPoint();
    }

    public void Setup(Transform[] points, float speed)
    {
        patrolPoints = points;
        agent.speed = speed;
    }

    void Update()
    {
        float distance = Vector3.Distance(transform.position,
                                          player.position);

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
        int i = Random.Range(0, patrolPoints.Length);
        agent.SetDestination(patrolPoints[i].position);
    }

    bool Arrived()
    {
        return !agent.pathPending && agent.remainingDistance < 0.5f;
    }
}