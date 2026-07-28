using System.Collections.Generic;
using UnityEngine;

namespace ShadowEscape.AI
{
    public class FieldOfView : MonoBehaviour
    {
        public float viewRadius = 10f;
        [Range(0, 360)]
        public float viewAngle = 90f;
        public LayerMask targetMask;
        public LayerMask obstacleMask;

        public Transform visibleTarget { get; private set; }

        private void Update()
        {
            FindVisibleTargets();
        }

        private void FindVisibleTargets()
        {
            visibleTarget = null;
            Collider2D[] targetsInViewRadius = Physics2D.OverlapCircleAll(transform.position, viewRadius, targetMask);

            foreach (var target in targetsInViewRadius)
            {
                Transform targetTransform = target.transform;
                Vector3 dirToTarget = (targetTransform.position - transform.position).normalized;

                if (Vector3.Angle(transform.up, dirToTarget) < viewAngle / 2)
                {
                    float dstToTarget = Vector3.Distance(transform.position, targetTransform.position);

                    // Check for obstacles
                    if (!Physics2D.Raycast(transform.position, dirToTarget, dstToTarget, obstacleMask))
                    {
                        visibleTarget = targetTransform;
                        break;
                    }
                }
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.white;
            Gizmos.DrawWireSphere(transform.position, viewRadius);

            Vector3 viewAngleA = DirFromAngle(-viewAngle / 2, false);
            Vector3 viewAngleB = DirFromAngle(viewAngle / 2, false);

            Gizmos.DrawLine(transform.position, transform.position + viewAngleA * viewRadius);
            Gizmos.DrawLine(transform.position, transform.position + viewAngleB * viewRadius);

            if (visibleTarget != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawLine(transform.position, visibleTarget.position);
            }
        }

        private Vector3 DirFromAngle(float angleInDegrees, bool angleIsGlobal)
        {
            if (!angleIsGlobal)
            {
                angleInDegrees -= transform.eulerAngles.z;
            }
            return new Vector3(Mathf.Sin(angleInDegrees * Mathf.Deg2Rad), Mathf.Cos(angleInDegrees * Mathf.Deg2Rad), 0);
        }
    }
}
