using UnityEngine;
using UnityEngine.AI;

namespace TestDemo.Demo3DAI
{
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class EnemyAIController : MonoBehaviour
    {
        private const float DetectRange = 14f;
        private const float LoseRange = 20f;
        private const float AttackRange = 8f;
        private const float PatrolArriveDistance = 0.8f;

        private enum State
        {
            Patrol,
            Chase,
            Attack,
            ReturnToPatrol
        }

        private Transform player;
        private Health selfHealth;
        private Health playerHealth;
        private Shooter shooter;
        private NavMeshAgent agent;
        private Vector3[] patrolPoints;
        private int patrolIndex;
        private State state;

        public void Initialize(Transform playerTarget, Health health, Shooter enemyShooter, Vector3[] points)
        {
            player = playerTarget;
            selfHealth = health;
            shooter = enemyShooter;
            patrolPoints = points;
            playerHealth = player.GetComponent<Health>();
        }

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
        }

        private void Start()
        {
            state = State.Patrol;
            SetDestination(CurrentPatrolPoint());
        }

        private void Update()
        {
            if (selfHealth == null || selfHealth.IsDead || player == null || playerHealth == null || playerHealth.IsDead)
            {
                agent.isStopped = true;
                return;
            }

            var distance = Vector3.Distance(transform.position, player.position);

            switch (state)
            {
                case State.Patrol:
                    UpdatePatrol(distance);
                    break;
                case State.Chase:
                    UpdateChase(distance);
                    break;
                case State.Attack:
                    UpdateAttack(distance);
                    break;
                case State.ReturnToPatrol:
                    UpdateReturn(distance);
                    break;
            }
        }

        private void UpdatePatrol(float distanceToPlayer)
        {
            agent.isStopped = false;

            if (distanceToPlayer <= DetectRange)
            {
                state = State.Chase;
                return;
            }

            if (!agent.pathPending && agent.remainingDistance <= PatrolArriveDistance)
            {
                patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
                SetDestination(CurrentPatrolPoint());
            }
        }

        private void UpdateChase(float distanceToPlayer)
        {
            if (distanceToPlayer > LoseRange)
            {
                state = State.ReturnToPatrol;
                SetDestination(CurrentPatrolPoint());
                return;
            }

            if (distanceToPlayer <= AttackRange)
            {
                state = State.Attack;
                agent.isStopped = true;
                return;
            }

            agent.isStopped = false;
            SetDestination(player.position);
        }

        private void UpdateAttack(float distanceToPlayer)
        {
            FacePlayer();

            if (distanceToPlayer > LoseRange)
            {
                state = State.ReturnToPatrol;
                agent.isStopped = false;
                SetDestination(CurrentPatrolPoint());
                return;
            }

            if (distanceToPlayer > AttackRange)
            {
                state = State.Chase;
                agent.isStopped = false;
                return;
            }

            agent.isStopped = true;
            shooter.TryShootAt(player.position + Vector3.up * 0.75f);
        }

        private void UpdateReturn(float distanceToPlayer)
        {
            if (distanceToPlayer <= DetectRange)
            {
                state = State.Chase;
                return;
            }

            agent.isStopped = false;
            if (!agent.pathPending && agent.remainingDistance <= PatrolArriveDistance)
            {
                state = State.Patrol;
                SetDestination(CurrentPatrolPoint());
            }
        }

        private Vector3 CurrentPatrolPoint()
        {
            if (patrolPoints == null || patrolPoints.Length == 0)
            {
                return transform.position;
            }

            patrolIndex = Mathf.Clamp(patrolIndex, 0, patrolPoints.Length - 1);
            return patrolPoints[patrolIndex];
        }

        private void SetDestination(Vector3 destination)
        {
            if (agent.isOnNavMesh)
            {
                agent.SetDestination(destination);
            }
        }

        private void FacePlayer()
        {
            var direction = player.position - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude <= 0.001f)
            {
                return;
            }

            var targetRotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, 420f * Time.deltaTime);
        }
    }
}
