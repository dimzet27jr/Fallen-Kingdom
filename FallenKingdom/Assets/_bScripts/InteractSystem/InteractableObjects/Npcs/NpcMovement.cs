using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class NpcMovement : MonoBehaviour
{
    public enum MovemntType { Idle, Patrol, Wander };
    [SerializeField]private MovemntType movemntType = MovemntType.Patrol;

    [Header("Patrol Settings")]
    public Transform[] waypoints;
    private int currentWaypoint = 0;

    [Header("Wander Settings")]
    public float wanderRadius = 5f;
    public float wanderTimer = 5f;
    private float timer;

    [Header("Greeting Settings")]
    public float greetDuration = 2f;          
    public float greetColliderRadius = 3f;    

    private bool isGreeting = false;
    private bool isPlayerNear = false;
    private Animator animator;
    private SphereCollider greetCollider;

    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        timer = wanderTimer;

        greetCollider = GetComponent<SphereCollider>();
        if (greetCollider == null)
            greetCollider = gameObject.AddComponent<SphereCollider>();

        greetCollider.isTrigger = true;
        greetCollider.radius = greetColliderRadius;

        agent.isStopped = false;
        isGreeting = false;

        if (movemntType == MovemntType.Patrol && waypoints.Length > 0)
        {
            agent.SetDestination(waypoints[currentWaypoint].position);
        }
    }

    void Update()
    {
        switch (movemntType)
        {
            case MovemntType.Patrol:
                Patrol();
                break;

            case MovemntType.Wander:
                Wander();
                break;

            case MovemntType.Idle:
            default:

                break;
        }
    }


    void Patrol()
    {
        if (!agent.isOnNavMesh)return;
        Debug.Log("On NavMesh");
        if (!agent.pathPending && agent.remainingDistance < 0.5f && !isWaiting)
        {
            //currentWaypoint = (currentWaypoint + 1) % waypoints.Length;
            //agent.SetDestination(waypoints[currentWaypoint].position);

            Debug.Log("Inside");
            currentWaypoint++;

            if (currentWaypoint == waypoints.Length)
            {
                currentWaypoint = 0;
                StartCoroutine(WaitAtEndOfPatrol());
            }
            else
            {
                agent.SetDestination(waypoints[currentWaypoint].position);
            }
        }
    }

    void Wander()
    {
        timer += Time.deltaTime;

        if (timer >= wanderTimer)
        {
            Vector3 newPos = RandomNavSphere(transform.position, wanderRadius, -1);
            agent.SetDestination(newPos);
            timer = 0;
        }
    }

    public static Vector3 RandomNavSphere(Vector3 origin, float dist, int layermask)
    {
        Vector3 randDirection = Random.insideUnitSphere * dist;
        randDirection += origin;

        NavMeshHit navhit;
        NavMesh.SamplePosition(randDirection, out navhit, dist, layermask);

        return navhit.position;
    }

    private bool isWaiting = false;

    IEnumerator WaitAtEndOfPatrol()
    {
        isWaiting = true;
        agent.isStopped = true;

        yield return new WaitForSeconds(5f);

        agent.isStopped = false;
        agent.SetDestination(waypoints[currentWaypoint].position);
        isWaiting = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        isPlayerNear = true;

        if (!isGreeting)
            StartCoroutine(GreetPlayer(other.transform));
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        isPlayerNear = false;

        if (!isGreeting)
            agent.isStopped = false;
    }

    IEnumerator GreetPlayer(Transform player)
    {
        if (isGreeting) yield break;

        isGreeting = true;
        agent.isStopped = true;

        Vector3 lookDir = (player.position - transform.position).normalized;
        lookDir.y = 0;
        if (lookDir != Vector3.zero)
            transform.rotation = Quaternion.LookRotation(lookDir);

        if (animator != null)
        {
            animator.SetTrigger("Greet");
            animator.SetBool("isMoving", false);
        }

        yield return new WaitForSeconds(greetDuration);

        if (!isPlayerNear)
        {
            agent.isStopped = false;
            isGreeting = false;
        }
        else
        {
            isGreeting = false;
        }
    }
}
