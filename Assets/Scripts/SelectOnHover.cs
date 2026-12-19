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
public class SelectOnHover : MonoBehaviour, IPointerEnterHandler, ISelectHandler, IPointerClickHandler, ISubmitHandler
{
    [Tooltip("(#DT-UISFX1) On = this button plays the Back sound instead of Confirm (BACK on the controls list).")]
    public bool backSound;

    public void OnPointerEnter(PointerEventData eventData)
    {
        Selectable selectable = GetComponent<Selectable>();
        if (selectable == null || !selectable.IsInteractable() || EventSystem.current == null)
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
