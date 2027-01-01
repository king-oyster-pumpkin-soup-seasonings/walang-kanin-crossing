using UnityEngine;
using UnityEngine.EventSystems;

public class DeselectOnUnhover : MonoBehaviour, IPointerExitHandler
{
    public void OnPointerExit(PointerEventData eventData)
    {
        Deselect();
    }

    public void Deselect()
    {
        if (EventSystem.current != null &&
            EventSystem.current.currentSelectedGameObject == gameObject)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }
}
