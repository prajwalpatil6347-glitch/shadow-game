using UnityEngine;
using System.Collections;
using ShadowEscape.Core;

namespace ShadowEscape.AI
{
    [RequireComponent(typeof(FieldOfView))]
    [RequireComponent(typeof(HearingSystem))]
    public class EnemyAI : MonoBehaviour, IDamageable
    {
        public EnemyState currentState;
        public float moveSpeed = 3f;
        public float chaseSpeed = 5f;
        
        [Header("Patrol")]
        public Transform[] patrolPoints;
        private int currentPatrolIndex;
        public float patrolWaitTime = 2f;
        private bool isWaiting;

        private FieldOfView fov;
        private Vector3 lastKnownPlayerPosition;

        private void Awake()
        {
            fov = GetComponent<FieldOfView>();
        }

        private void Start()
        {
            ChangeState(EnemyState.Patrol);
        }

        private void Update()
        {
            CheckVision();

            switch (currentState)
            {
                case EnemyState.Idle:
                    break;
                case EnemyState.Patrol:
                    PatrolBehavior();
                    break;
                case EnemyState.Investigate:
                    InvestigateBehavior();
                    break;
                case EnemyState.Chase:
                    ChaseBehavior();
                    break;
            }
        }

        private void ChangeState(EnemyState newState)
        {
            currentState = newState;
            isWaiting = false;
        }

        private void CheckVision()
        {
            if (fov.visibleTarget != null)
            {
                lastKnownPlayerPosition = fov.visibleTarget.position;
                ChangeState(EnemyState.Chase);
            }
            else if (currentState == EnemyState.Chase)
            {
                // Lost sight
                ChangeState(EnemyState.Investigate);
            }
        }

        private void PatrolBehavior()
        {
            if (patrolPoints.Length == 0) return;

            Transform targetPoint = patrolPoints[currentPatrolIndex];
            MoveTowards(targetPoint.position, moveSpeed);

            if (Vector2.Distance(transform.position, targetPoint.position) < 0.2f && !isWaiting)
            {
                StartCoroutine(WaitAtPatrolPoint());
            }
        }

        private IEnumerator WaitAtPatrolPoint()
        {
            isWaiting = true;
            yield return new WaitForSeconds(patrolWaitTime);
            currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
            isWaiting = false;
        }

        private void InvestigateBehavior()
        {
            MoveTowards(lastKnownPlayerPosition, moveSpeed);

            if (Vector2.Distance(transform.position, lastKnownPlayerPosition) < 0.2f)
            {
                if (!isWaiting)
                {
                    StartCoroutine(SearchAndReturn());
                }
            }
        }

        private IEnumerator SearchAndReturn()
        {
            isWaiting = true;
            // Look around logic could go here
            yield return new WaitForSeconds(3f);
            ChangeState(EnemyState.Patrol);
        }

        private void ChaseBehavior()
        {
            if (fov.visibleTarget != null)
            {
                MoveTowards(fov.visibleTarget.position, chaseSpeed);
            }
        }

        private void MoveTowards(Vector3 targetPos, float speed)
        {
            // Rotate towards target
            Vector3 dir = (targetPos - transform.position).normalized;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
            transform.rotation = Quaternion.Euler(0, 0, angle);

            // Move
            transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);
        }

        // Called via SendMessage from HearingSystem
        public void OnHeardSound(Vector3 position)
        {
            if (currentState != EnemyState.Chase)
            {
                lastKnownPlayerPosition = position;
                ChangeState(EnemyState.Investigate);
            }
        }

        public void TakeDamage(float amount)
        {
            // Health logic can be expanded, just an example response
            Debug.Log($"Enemy took {amount} damage.");
            // Transition to investigate or attack when hit
            ChangeState(EnemyState.Investigate);
        }
    }
}
