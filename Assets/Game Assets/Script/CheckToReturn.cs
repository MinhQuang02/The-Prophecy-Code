using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;


public class CheckToReturn : MonoBehaviour, IPointerClickHandler
{
    public int x_first;
    public int y_first;
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            Vector3 pos = transform.parent.localPosition;
            pos.x = x_first;
            pos.y = y_first;
            transform.parent.localPosition = pos;
        }
    }
}
