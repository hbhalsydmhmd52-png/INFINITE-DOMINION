using UnityEngine;
using UnityEngine.EventSystems;

namespace InfiniteDominion.UI
{
    /// <summary>
    /// Attach to the joystick background UI object.
    /// Assign a child handle RectTransform and set the movement radius.
    /// </summary>
    public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform background;
        [SerializeField] private RectTransform handle;
        [SerializeField, Min(1f)] private float movementRadius = 60f;

        public Vector2 Direction { get; private set; }

        private void Awake()
        {
            if (background == null)
                background = transform as RectTransform;
        }

        public void OnPointerDown(PointerEventData eventData) => OnDrag(eventData);

        public void OnDrag(PointerEventData eventData)
        {
            if (background == null || handle == null)
                return;

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    background, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
                return;

            Vector2 normalized = Vector2.ClampMagnitude(localPoint / movementRadius, 1f);
            Direction = normalized;
            handle.anchoredPosition = normalized * movementRadius;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            Direction = Vector2.zero;
            if (handle != null)
                handle.anchoredPosition = Vector2.zero;
        }
    }
}
