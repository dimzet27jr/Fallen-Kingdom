using UnityEngine;
using UnityEngine.AI;

[RequireComponent (typeof(NavMeshAgent))]
[RequireComponent(typeof(Animator))]
public class NpcAnimatorManager : MonoBehaviour
{
    private NavMeshAgent agent;
    private Animator animator;

    [Header("Animator Parameters")]
    public string speedParam = "Speed";
    public string isMoving = "isMoving";
    public string greetTrigger = "Greet";

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        float speed = agent.velocity.magnitude;

        animator.SetFloat(speedParam, speed);

        bool isMovingNow = !agent.isStopped && agent.hasPath && agent.remainingDistance > agent.stoppingDistance;

        animator.SetBool(isMoving, isMovingNow);
    }
}
