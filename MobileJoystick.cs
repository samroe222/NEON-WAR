using UnityEngine;
using UnityEngine.EventSystems;

public class MobileJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public PlayerController player;
    Vector2 start;
    RectTransform rect;
    void Awake() { rect = GetComponent<RectTransform>(); }
    public void OnPointerDown(PointerEventData e) { OnDrag(e); }
    public void OnDrag(PointerEventData e)
    {
        Vector2 local;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, e.position, e.pressEventCamera, out local);
        Vector2 input = Vector2.ClampMagnitude(local / 75f, 1f);
        if (player) player.MoveInput = input;
    }
    public void OnPointerUp(PointerEventData e) { if (player) player.MoveInput = Vector2.zero; }
}
