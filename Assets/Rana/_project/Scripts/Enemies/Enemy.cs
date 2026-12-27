using UnityEngine;
using UnityEngine.AI;

namespace Puzventure.Rana
{
    public class Enemy : MonoBehaviour
    {
        [SerializeField] private Transform[] patrolPoints;
        [SerializeField] private float sightRange = 8f;
        [SerializeField] private float loseRange = 12f;

        private NavMeshAgent agent;
        private Transform player;
        private Transform carryPoint;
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
                carryPoint = FindCarryPoint(player);
            }

            GoToRandomPoint();
        }

        public void Setup(Transform[] points, float speed)
        {
            patrolPoints = points;
            if (agent != null)
            {
                agent.speed = speed;
            }
        }

        void Update()
        {
            if (agent == null || !agent.isOnNavMesh) return;

            bool wants = player != null && HasCargo();
            float distance = player != null
                ? Vector3.Distance(transform.position, player.position)
                : float.MaxValue;

            if (!chasing && wants && distance < sightRange)
            {
                chasing = true;
            }
            else if (chasing && (!wants || distance > loseRange))
            {
                chasing = false;
                agent.ResetPath();
                GoToRandomPoint();
            }

            if (chasing && player != null)
            {
                agent.SetDestination(player.position);
            }
            else if (Arrived())
            {
                GoToRandomPoint();
            }
        }

        private bool HasCargo()
        {
            return carryPoint != null && carryPoint.childCount > 0;
        }

        private Transform FindCarryPoint(Transform root)
        {
            Transform direct = root.Find("CarryPoint");
            if (direct != null) return direct;

            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            {
                if (t.name == "CarryPoint")
                    return t;
            }

            return null;
        }

        void GoToRandomPoint()
        {
            if (patrolPoints == null || patrolPoints.Length == 0) return;

            int i = Random.Range(0, patrolPoints.Length);
            if (patrolPoints[i] != null)
            {
                agent.SetDestination(patrolPoints[i].position);
            }
        }

        bool Arrived()
        {
            return !agent.pathPending && agent.remainingDistance < 0.5f;
        }
    }
}