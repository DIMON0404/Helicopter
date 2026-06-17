using UnityEngine;

namespace CameraFollow
{
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform followedObject;
        [SerializeField] private float verticalAngle;
        
        [SerializeField] private float allowedAngle;
        [SerializeField] private float distance;
        [SerializeField] private float angleForce;
        [SerializeField] private float distanceForce;
        
        private void Start()
        {
            Vector3 targetPosition = CalculateTargetPosition();
            transform.position = targetPosition;
            transform.LookAt(followedObject);
        }

        private void LateUpdate()
        {
            
            Vector3 targetPosition = CalculateTargetPosition();

            Vector3 directionVector = targetPosition - transform.position;
            float distanceScalar = directionVector.magnitude;
            float relativeDifference = distanceScalar / distance;
            float speed = (relativeDifference * relativeDifference + 1f) * distanceForce;
            float delta = speed * Time.deltaTime;

            if (distanceScalar - delta < 0f)
            {
                transform.position = targetPosition;
            }
            else
            {
                Vector3 vectorDelta = delta * directionVector.normalized;
                transform.position += vectorDelta;
            }

            transform.LookAt(followedObject);
        }

        private Vector3 CalculateTargetPosition()
        {
            float height = distance * Mathf.Sin(verticalAngle * Mathf.Deg2Rad);
            Vector3 targetPosition = -followedObject.forward;
            targetPosition.y = 0;
            targetPosition = targetPosition.normalized * distance;
            targetPosition.y = height;
            targetPosition += followedObject.position;
            return targetPosition;
        }
    }
}