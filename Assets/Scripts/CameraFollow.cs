using UnityEngine;

namespace PirateSurvivors
{
    public class CameraFollow : MonoBehaviour
    {
        [Header("Follow Settings")]
        public Transform target;
        public float smoothTime = 0.3f;
        public Vector3 offset = new Vector3(0, 0, -10);
        
        private Vector3 velocity = Vector3.zero;
        
        void Start()
        {
            if (target == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                    target = player.transform;
            }
        }
        
        void LateUpdate()
        {
            if (target == null) return;
            
            Vector3 targetPosition = target.position + offset;
            transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
        }
    }
}