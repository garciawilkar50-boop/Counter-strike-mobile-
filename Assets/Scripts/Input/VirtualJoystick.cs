using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Joystick simple: devuelve un Vector2 normalizado del control.
/// Crear UI: image base y knob. Este script en el knob.
/// </summary>
public class VirtualJoystick : MonoBehaviour, IDragHandler, IPointerUpHandler, IPointerDownHandler
{
    private RectTransform background;
    private RectTransform knob;
    private Vector2 input = Vector2.zero;
    public float handleLimit = 100f;

    void Start()
    {
        knob = transform as RectTransform;
        background = transform.parent as RectTransform;
    }

    public virtual void OnDrag(PointerEventData ped)
    {
        Vector2 pos;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(background, ped.position, ped.pressEventCamera, out pos))
        {
            pos.x = (pos.x / background.sizeDelta.x) * 2;
            pos.y = (pos.y / background.sizeDelta.y) * 2;
            input = new Vector2(pos.x, pos.y);
            input = (input.magnitude > 1.0f) ? input.normalized : input;
            knob.anchoredPosition = new Vector2(input.x * handleLimit, input.y * handleLimit);
        }
    }

    public virtual void OnPointerDown(PointerEventData ped) { OnDrag(ped); }

    public virtual void OnPointerUp(PointerEventData ped)
    {
        input = Vector2.zero;
        knob.anchoredPosition = Vector2.zero;
    }

    public float Horizontal() { return input.x; }
    public float Vertical() { return input.y; }
    public Vector2 Direction() { return input; }
}
