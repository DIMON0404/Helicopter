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
        [SerializeField] private float cameraSpeed;
        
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

            float deltaStep = (relativeDifference > 1f ? relativeDifference : 1f) * Time.deltaTime * cameraSpeed;
            transform.Translate(deltaStep * directionVector, Space.World);
            
            directionVector = followedObject.position - transform.position;
            Quaternion targetRotation = Quaternion.LookRotation(directionVector, Vector3.up);
            float angle = Quaternion.Angle(transform.rotation, targetRotation);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, angle);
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