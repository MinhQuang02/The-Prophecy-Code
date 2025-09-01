using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class ClickDetectorMonsterMini2 : MonoBehaviour, IPointerClickHandler
{
    public Texture bgItem;
    public ItemShopMiniManagement ItemMiniManagement;

    public SettingsDatabase sdtb;

    public void OnPointerClick(PointerEventData eventData)
    {
        RawImage rawImage = GetComponent<RawImage>();
        if (rawImage.color.a == 0f || rawImage.texture == bgItem)
        {
            return;
        }

        if (eventData.button == PointerEventData.InputButton.Left)
        {
            if (sdtb.gameplay_settings[1] == 1)
            {

                ItemMiniManagement.remainChange(rawImage.texture);
                
            }
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {

            if (sdtb.gameplay_settings[1] == 2)
            {

                ItemMiniManagement.remainChange(rawImage.texture);
                
            }
        }
    }
}
