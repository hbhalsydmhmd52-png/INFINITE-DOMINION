using UnityEngine;

namespace InfiniteDominion.Player
{
    public class ThirdPersonCameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 3.2f, -5.5f);
        [SerializeField, Min(0.01f)] private float smoothSpeed = 8f;
        [SerializeField] private Vector3 lookAtOffset = new Vector3(0f, 1.4f, 0f);

        private void LateUpdate()
        {
            if (target == null)
                return;

            Vector3 desiredPosition = target.position + target.TransformDirection(offset);
            transform.position = Vector3.Lerp(
                transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

            Vector3 lookPoint = target.position + lookAtOffset;
            Vector3 direction = lookPoint - transform.position;
            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion desiredRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation, desiredRotation, smoothSpeed * Time.deltaTime);
            }
        }

        public void SetTarget(Transform newTarget) => target = newTarget;
    }
}
