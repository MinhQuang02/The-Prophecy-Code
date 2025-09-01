using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class ClickDetectorMonsterMini : MonoBehaviour, IPointerClickHandler
{
    public Texture bgItem;
    public MonsterMiniManagement MonsterMiniManagement;
    public SpellMiniManagement SpellMiniManagement;
    public ItemMiniManagement ItemMiniManagement;

    public SettingsDatabase sdtb;
    public int type;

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
                if (type == 1) // Monster Mini
                {
                    MonsterMiniManagement.remainChange(rawImage.texture);
                }
                else if (type == 2) // Spell Mini
                {
                    SpellMiniManagement.remainChange(rawImage.texture);
                }
                else if (type == 3) // Item Mini
                {
                    ItemMiniManagement.remainChange(rawImage.texture);
                }
            }
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {

            if (sdtb.gameplay_settings[1] == 2)
            {
                if (type == 1) // Monster Mini
                {
                    MonsterMiniManagement.remainChange(rawImage.texture);
                }
                else if (type == 2) // Spell Mini
                {
                    SpellMiniManagement.remainChange(rawImage.texture);
                }
                else if (type == 3) // Item Mini
                {
                    ItemMiniManagement.remainChange(rawImage.texture);
                }
            }
        }
    }
}
