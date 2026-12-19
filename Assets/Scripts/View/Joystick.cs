// Touch joystick for the hiding phase: left/right to move, push down to crouch, up to stand.
using UnityEngine;
using UnityEngine.EventSystems;

namespace Wall1v1
{
    public class Joystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public RectTransform knob;
        public float x;
        public bool held;
        public System.Action<bool> onCrouch; // asks for a stance change
        public bool crouch;

        public void OnPointerDown(PointerEventData e) { held = true; Move(e); }
        public void OnDrag(PointerEventData e) => Move(e);
        public void OnPointerUp(PointerEventData e) { held = false; x = 0; if (knob) knob.anchoredPosition = Vector2.zero; }

        void Move(PointerEventData e)
        {
            var rt = (RectTransform)transform;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, e.position, e.pressEventCamera, out var local)) return;
            float max = rt.rect.width * .36f;
            var v = Vector2.ClampMagnitude(local - rt.rect.center, max);
            if (knob) knob.anchoredPosition = v;
            float nx = v.x / max; x = Mathf.Abs(nx) < .15f ? 0 : nx;
            float ny = v.y / max;
            bool want = ny < -.55f ? true : ny > .55f ? false : crouch;
            if (want != crouch) onCrouch?.Invoke(want);
        }
    }
}
