using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// (#DT-HOVER1) On a menu button: the mouse pointing at it selects it, so the pause and results screens show one
/// highlighted button at a time. Before, the button picked with the keyboard / gamepad stayed yellow while the mouse
/// lit up another one. The buttons' Highlighted colour is their Normal colour, so only the selected one is yellow.
/// (#DT-UISFX1) It also plays the menu sounds (UISounds).
/// </summary>
[RequireComponent(typeof(Selectable))]
public class SelectOnHover : MonoBehaviour, IPointerEnterHandler, IPointerMoveHandler, IPointerDownHandler, ISelectHandler, IPointerClickHandler, ISubmitHandler
{
    [Tooltip("(#DT-UISFX1) On = this button plays the Back sound instead of Confirm (BACK on the controls list).")]
    public bool backSound;

    // (2026-12-28 #MENU-STILL1) A menu that appears under a mouse or a finger that is still does not choose that button: BACK of
    // the controls list is over other buttons of the pause. The pointer chooses from when it moves, or when it presses.
    const float PointerMoves = 4f;   // pixels
    static bool pointerWaits;
    static Vector2 pointerAtStart;

    void OnEnable()
    {
        pointerWaits = true;
        pointerAtStart = Input.mousePosition;
    }

    public void OnPointerEnter(PointerEventData eventData) { PointAt(eventData); }
    public void OnPointerMove(PointerEventData eventData) { if (pointerWaits) PointAt(eventData); }
    public void OnPointerDown(PointerEventData eventData) { pointerWaits = false; PointAt(eventData); }

    void PointAt(PointerEventData eventData)
    {
        if (pointerWaits && (eventData.position - pointerAtStart).sqrMagnitude <= PointerMoves * PointerMoves)
            return;
        pointerWaits = false;
        Selectable selectable = GetComponent<Selectable>();
        if (selectable == null || !selectable.IsInteractable() || EventSystem.current == null
            || EventSystem.current.currentSelectedGameObject == gameObject)
            return;
        EventSystem.current.SetSelectedGameObject(gameObject);
    }

    // (2026-12-19 #DT-UISFX1) Hover sound each time it gets selected: the mouse (above) or keyboard / gamepad moving to it.
    // A menu opening selects its first button with UISounds.SelectQuietly, so that one is silent.
    public void OnSelect(BaseEventData eventData) { UISounds.Hover(); }

    // (#DT-UISFX1) Confirm (or Back) sound when a button is pressed; sliders make no press sound.
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left) Pressed();
    }

    public void OnSubmit(BaseEventData eventData) { Pressed(); }

    void Pressed()
    {
        Button button = GetComponent<Button>();
        if (button == null || !button.IsInteractable()) return;
        if (backSound) UISounds.Back(); else UISounds.Confirm();
    }
}
