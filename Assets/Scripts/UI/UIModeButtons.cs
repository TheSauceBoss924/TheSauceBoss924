using UnityEngine;
using UnityEngine.EventSystems;

// Lets canvas buttons close their mode on UIModeStack. A button's On Click () list can't call a static method,
// so put this on the canvas prefab and point the button at one of these methods instead:
//   PauseCanvas Continue button -> UIModeButtons.ClosePause
//   MapCanvas Exit button       -> UIModeButtons.CloseMap
//
// First Selected is the button highlighted when the canvas opens, so a gamepad can press it straight away
// (a mouse doesn't need it).
public class UIModeButtons : MonoBehaviour
{
    [Tooltip("The button that's selected when this canvas opens, so it works with a gamepad straight away.")]
    [SerializeField] private GameObject firstSelected;

    private void OnEnable()
    {
        if (firstSelected != null && EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(firstSelected);
        }
    }

    public void ClosePause() => UIModeStack.ClosePause();
    public void CloseMap() => UIModeStack.CloseMap();
}
