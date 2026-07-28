using UnityEngine;
using System.Collections;
using ShadowEscape.Core;

namespace ShadowEscape.Core
{
    public class CameraManager : Singleton<CameraManager>
    {
        public Transform target;
        public float smoothSpeed = 5f;
        public Vector3 offset = new Vector3(0, 0, -10f);

        [Header("Screen Shake")]
        public float shakeDuration = 0f;
        public float shakeMagnitude = 0.7f;
        public float dampingSpeed = 1.0f;
        
        private Vector3 initialPosition;
        private Camera cam;

        protected override void Awake()
        {
            base.Awake();
            cam = GetComponent<Camera>();
        }

        private void LateUpdate()
        {
            if (target == null) return;

            Vector3 desiredPosition = target.position + offset;
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

            if (shakeDuration > 0)
            {
                transform.position = smoothedPosition + Random.insideUnitSphere * shakeMagnitude;
                shakeDuration -= Time.deltaTime * dampingSpeed;
            }
            else
            {
                shakeDuration = 0f;
                transform.position = smoothedPosition;
            }
        }

        public void TriggerShake(float duration, float magnitude)
        {
            shakeDuration = duration;
            shakeMagnitude = magnitude;
        }
    }
}
