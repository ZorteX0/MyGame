using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Touch-friendly virtual joystick. Put this on the joystick background Image (must receive raycasts).
/// Child: handle Image, anchored at center. Assign Background + Handle in the inspector.
/// </summary>
public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] RectTransform background;
    [SerializeField] RectTransform handle;
    [SerializeField] float handleRange = 80f;

    Vector2 _direction;

    /// <summary>Stick deflection; magnitude 0–1, X/Y aligned with screen.</summary>
    public Vector2 Direction => _direction;

    void Awake()
    {
        if (background == null)
            background = transform as RectTransform;
    }

    public void OnPointerDown(PointerEventData eventData) => OnDrag(eventData);

    public void OnDrag(PointerEventData eventData)
    {
        if (background == null)
            return;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            background,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPoint);

        localPoint = Vector2.ClampMagnitude(localPoint, handleRange);
        if (handle != null)
            handle.anchoredPosition = localPoint;

        _direction = handleRange > 0.001f ? localPoint / handleRange : Vector2.zero;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        _direction = Vector2.zero;
        if (handle != null)
            handle.anchoredPosition = Vector2.zero;
    }
}
