using UnityEngine;
using ShadowEscape.Core;

namespace ShadowEscape.Player
{
    public class PlayerInteraction : MonoBehaviour
    {
        public float interactionRadius = 2f;
        public LayerMask interactableMask;

        private IInteractable currentInteractable;

        private void Update()
        {
            FindNearestInteractable();

            if (InputManager.Instance.InteractPressed && currentInteractable != null)
            {
                currentInteractable.Interact(this.gameObject);
            }
        }

        private void FindNearestInteractable()
        {
            Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, interactionRadius, interactableMask);
            
            float nearestDistance = float.MaxValue;
            IInteractable nearestInteractable = null;

            foreach (var coll in colliders)
            {
                IInteractable interactable = coll.GetComponent<IInteractable>();
                if (interactable != null)
                {
                    float distance = Vector2.Distance(transform.position, coll.transform.position);
                    if (distance < nearestDistance)
                    {
                        nearestDistance = distance;
                        nearestInteractable = interactable;
                    }
                }
            }

            currentInteractable = nearestInteractable;

            // In a full implementation, you would trigger a UI prompt here if currentInteractable changed.
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, interactionRadius);
        }
    }
}
