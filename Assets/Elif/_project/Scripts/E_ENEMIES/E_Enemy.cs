using UnityEngine;
using UnityEngine.AI;

public class E_Enemy : MonoBehaviour
{
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private float sightRange = 8f;   // seni görür
    [SerializeField] private float loseRange = 12f;   // vazgeçer

    private NavMeshAgent agent;      // bacakları
    private Transform player;        // kovaladığı
    private E_PlayerCarry carry;     // oyuncunun elleri
    private bool chasing;            // false = devriye, true = kovalama

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();  // Setup'tan önce
    }

    void Start()
    {
        // dünyanın geri kalanı: oyuncuyu bul
        player = GameObject.FindWithTag("Player").transform;
        carry = player.GetComponent<E_PlayerCarry>();
        GoToRandomPoint();
    }

    // dalga üreticisi, kopyayı yaptıktan hemen sonra bunu çağırır
    public void Setup(Transform[] points, float speed)
    {
        patrolPoints = points;
        agent.speed = speed;
    }

    void Update()
    {
        // ne kadar uzaktasın, seni istiyor mu?
        float distance = Vector3.Distance(transform.position, player.position);
        bool wants = carry == null || carry.IsCarrying();

        // Devriye → Kovalama: seni istiyor ve yakınsın
        if (!chasing && wants && distance < sightRange) chasing = true;

        // Kovalama → Devriye: artık istemiyor ya da kaçtın
        if (chasing && (!wants || distance > loseRange))
        {
            chasing = false;
            GoToRandomPoint();
        }

        // kovalarken: peşinden git · devriyede: sıradaki noktaya
        if (chasing) agent.SetDestination(player.position);
        else if (Arrived()) GoToRandomPoint();
    }

    // devriye noktalarından birine git, rastgele seçilmiş
    void GoToRandomPoint()
    {
        int i = Random.Range(0, patrolPoints.Length);
        agent.SetDestination(patrolPoints[i].position);
    }

    // gittiği noktaya vardı mı?
    bool Arrived()
    {
        return !agent.pathPending && agent.remainingDistance < 0.5f;
    }
}