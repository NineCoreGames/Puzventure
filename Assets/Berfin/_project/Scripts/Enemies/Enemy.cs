using UnityEngine;
using UnityEngine.AI;

namespace Berfin
{
    public class Enemy : MonoBehaviour
    {
        [SerializeField] private Transform[] patrolPoints;
        [SerializeField] private float sightRange = 8f;
        [SerializeField] private float loseRange = 12f;

        private NavMeshAgent agent;
        private Transform player;
        private RuneCarrier carry;
        private bool chasing;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
        }

        private void Start()
        {
            GameObject playerObj = GameObject.FindWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
                carry = playerObj.GetComponent<RuneCarrier>();
            }

            GoToRandomPoint();
        }

        public void Setup(Transform[] points, float speed)
        {
            patrolPoints = points;

            if (agent == null)
            {
                agent = GetComponent<NavMeshAgent>();
            }

            if (agent != null)
            {
                agent.speed = speed;
            }

            if (patrolPoints != null && patrolPoints.Length > 0 && agent != null && agent.isOnNavMesh)
            {
                GoToRandomPoint();
            }
        }


        private void Update()
        {
            if (player == null || agent == null || !agent.isOnNavMesh) return;

            float distance = Vector3.Distance(transform.position, player.position);
            bool wants = carry != null && carry.HasRune;

            if (!chasing && wants && distance < sightRange)
            {
                chasing = true;
            }
            else if (chasing && (!wants || distance > loseRange))
            {
                chasing = false;
                GoToRandomPoint();
            }

            if (chasing)
            {
                agent.SetDestination(player.position);
            }
            else if (Arrived())
            {
                GoToRandomPoint();
            }
        }

        private void GoToRandomPoint()
        {
            if (patrolPoints == null || patrolPoints.Length == 0) return;
            if (agent == null || !agent.isOnNavMesh) return;

            int i = Random.Range(0, patrolPoints.Length);
            if (patrolPoints[i] != null)
            {
                agent.SetDestination(patrolPoints[i].position);
            }
        }

        private bool Arrived()
        {
            return !agent.pathPending && agent.remainingDistance < 0.5f;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player")) return;

            if (other.TryGetComponent<RuneCarrier>(out var carrier) && carrier.HasRune)
            {
                carrier.DropActiveRune();
                chasing = false;
                GoToRandomPoint();
            }
        }
    }
}
