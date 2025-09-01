using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class ClickDetectorShopMini : MonoBehaviour, IPointerClickHandler
{
    public Texture bgItem;
    public MonsterShopMiniManagement MonsterMiniManagement;
    public SpellShopMiniManagement SpellMiniManagement;
    public ItemShopMiniManagement ItemMiniManagement;

    public SettingsDatabase sdtb;
    public ShopDatabase ddtb;
    public int type;
    public int location;

    public void OnPointerClick(PointerEventData eventData)
    {
        RawImage rawImage = GetComponent<RawImage>();
        if (rawImage.color.a == 0f || rawImage.texture == bgItem)
        {
            return;
        }

        if (eventData.button == PointerEventData.InputButton.Left)
        {
            if (sdtb.gameplay_settings[0] == 1)
            {
                if (type == 1)
                {
                    ddtb.delIteminDeck(location);
                }
                else if (type == 2)
                {
                    int firstIndex = (ddtb.pageNowforCards - 1) * 10 + location;
                    ddtb.delCardinDeck(firstIndex);
                }
                else if (type == 3)
                {
                    ddtb.inserMonstertCardToDeck(location);
                }
                if (type == 4)
                {
                    ddtb.inserSpellCardToDeck(location);
                }
            }
            if (sdtb.gameplay_settings[1] == 1)
            {
                if (type == 1)
                {
                    ItemMiniManagement.remainChange(rawImage.texture);
                }
                else if (type == 2)
                {
                    MonsterMiniManagement.remainChange(rawImage.texture);
                }
                else if (type == 3)
                {
                    MonsterMiniManagement.remainChange(rawImage.texture);
                }
                if (type == 4)
                {
                    SpellMiniManagement.remainChange(rawImage.texture);
                }
            }
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            if (sdtb.gameplay_settings[0] == 2)
            {
                if (type == 1)
                {
                    ddtb.delIteminDeck(location);
                }
                else if (type == 2)
                {
                    int firstIndex = (ddtb.pageNowforCards - 1) * 10 + location;
                    ddtb.delCardinDeck(firstIndex);
                }
                else if (type == 3)
                {
                    ddtb.inserMonstertCardToDeck(location);
                }
                if (type == 4)
                {
                    ddtb.inserSpellCardToDeck(location);
                }
            }
            if (sdtb.gameplay_settings[1] == 2)
            {
                if (type == 1)
                {
                    ItemMiniManagement.remainChange(rawImage.texture);
                }
                else if (type == 2)
                {
                    MonsterMiniManagement.remainChange(rawImage.texture);
                }
                else if (type == 3)
                {
                    MonsterMiniManagement.remainChange(rawImage.texture);
                }
                if (type == 4)
                {
                    SpellMiniManagement.remainChange(rawImage.texture);
                }
            }
        }
    }
}
