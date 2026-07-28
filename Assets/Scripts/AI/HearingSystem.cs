using UnityEngine;
using ShadowEscape.Core;

namespace ShadowEscape.AI
{
    public struct SoundEvent
    {
        public Vector3 position;
        public float radius;
    }

    public class HearingSystem : MonoBehaviour
    {
        public float hearingRadius = 15f;

        private void OnEnable()
        {
            EventBus.Subscribe<SoundEvent>(OnSoundEvent);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<SoundEvent>(OnSoundEvent);
        }

        private void OnSoundEvent(SoundEvent evt)
        {
            float distance = Vector3.Distance(transform.position, evt.position);
            
            // Check if within hearing range of the AI + the sound's volume radius
            if (distance <= hearingRadius + evt.radius)
            {
                // Trigger AI investigation logic viaSendMessage or interface
                SendMessage("OnHeardSound", evt.position, SendMessageOptions.DontRequireReceiver);
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, hearingRadius);
        }
    }
}
