using UnityEngine;

namespace InfiniteDominion.Player
{
    public interface IPlayerInteractable
    {
        void Interact(GameObject interactor);
    }

    public class PlayerInteraction : MonoBehaviour
    {
        [SerializeField] private Camera playerCamera;
        [SerializeField, Min(0.5f)] private float interactionDistance = 3f;

        private void Awake()
        {
            if (playerCamera == null)
                playerCamera = Camera.main;
        }

        /// <summary>Connect this method to the mobile Interact UI button.</summary>
        public void TryInteract()
        {
            if (playerCamera == null)
                return;

            Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
            if (!Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
                return;

            MonoBehaviour[] components = hit.collider.GetComponentsInParent<MonoBehaviour>();
            foreach (MonoBehaviour component in components)
            {
                if (component is IPlayerInteractable interactable)
                {
                    interactable.Interact(gameObject);
                    return;
                }
            }
        }
    }
}
