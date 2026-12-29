using UnityEngine;
using UnityEngine.AI;

public class A_Enemy : MonoBehaviour
{
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private float sightRange = 8f;   // seni gorur: kovalamaya baslar
    [SerializeField] private float loseRange = 12f;   // vazgecer: devriyeye doner

    private NavMeshAgent agent;      // bacaklari
    private Transform player;        // kovaladigi oyuncu
    private A_PlayerCarry carry;     // oyuncunun elleri (kafasindaki taslar)
    private bool chasing;            // false = devriye, true = kovalama

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();   // Setup'tan once lazim
    }

    void Start()
    {
        // dunyanin geri kalani: oyuncuyu bul
        player = GameObject.FindWithTag("Player").transform;
        carry = player.GetComponent<A_PlayerCarry>();
        GoToRandomPoint();
    }

    // dalga spawner'i yeni kopyayi yapar yapmaz bunu cagirir (Adim 3)
    public void Setup(Transform[] points, float speed)
    {
        patrolPoints = points;
        agent.speed = speed;
    }

    void Update()
    {
        // ne kadar uzaktasin - ve seni istiyor mu?
        float distance = Vector3.Distance(transform.position, player.position);
        bool wants = carry == null || carry.IsCarrying();

        // Devriye -> Kovalama: seni istiyor ve yakindasin
        if (!chasing && wants && distance < sightRange) chasing = true;

        // Kovalama -> Devriye: artik istemiyor ya da kactin
        if (chasing && (!wants || distance > loseRange))
        {
            chasing = false;
            GoToRandomPoint();
        }

        // kovalama: seni takip et - devriye: bir sonraki noktaya
        if (chasing) agent.SetDestination(player.position);
        else if (Arrived()) GoToRandomPoint();
    }

    // devriye noktalarindan birine yuru - rastgele secilir
    void GoToRandomPoint()
    {
        int i = Random.Range(0, patrolPoints.Length);
        agent.SetDestination(patrolPoints[i].position);
    }

    // gittigi noktaya vardi mi?
    bool Arrived()
    {
        return !agent.pathPending && agent.remainingDistance < 0.5f;
    }
}