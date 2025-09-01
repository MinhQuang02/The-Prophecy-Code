using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class ItemShopMiniManagement : MonoBehaviour
{
    public int currentMonsterIndex = 0;

    public RawImage ImageToChange;
    public TextMeshProUGUI remainToChange;
    public TextMeshProUGUI NameToChange;
    public TextMeshProUGUI EffectToChange;
    public TextMeshProUGUI ManaToChange;

    public Database dtb;
    public ItemsDatabase idtb;

    public GameObject MonsterMiniPrefab;
    public GameObject miniPrefab2;
    public TextMeshProUGUI miniPrefab2TextX;
    public TextMeshProUGUI miniPrefab2TextY;
    public RawImage miniPrefab2ImageX;
    public RawImage miniPrefab2ImageY;

    public GameObject miniPrefab3;
    public TextMeshProUGUI miniPrefab3TextX;
    public TextMeshProUGUI miniPrefab3TextY;
    public TextMeshProUGUI miniPrefab3TextZ;
    public RawImage miniPrefab3ImageX;
    public RawImage miniPrefab3ImageY;
    public RawImage miniPrefab3ImageZ;

    public void remainChange(Texture MonsterTextures)
    {
        // Đưa vị trí của MonsterMiniPrefab tới vị trí local là x = 2776, y = 1570.2
        MonsterMiniPrefab.transform.localPosition = new Vector3(2776f, 1570.2f, MonsterMiniPrefab.transform.localPosition.z);
        findIndexfromTextures(MonsterTextures);
        ImageToChange.texture = MonsterTextures;
        NameToChange.text = idtb.ItemNamess[currentMonsterIndex];
        remainToChange.text = ToShortStringWithSuffix(idtb.itemPrice[currentMonsterIndex]);
        EffectToChange.text = idtb.itemDescriptions[currentMonsterIndex];
        ManaToChange.text = idtb.itemMana[currentMonsterIndex].ToString("F1");

        // Cập nhật các chỉ số của item
        int count = 0;
        for (int i = 0; i < 8; i++)
        {
            if (idtb.itemStats[currentMonsterIndex, i] != 0f)
            {
                count++;
            }
        }

        if (count == 2)
        {
            // Đưa vị trí của miniPrefab3 về vị trí local là x = 811, y = -561.6
            miniPrefab3.transform.localPosition = new Vector3(811f, -561.6f, miniPrefab3.transform.localPosition.z);
            // Đưa vị trí của miniPrefab2 về vị trí local là x = 812.1, y = -470.3
            miniPrefab2.transform.localPosition = new Vector3(812.1f, -470.3f, miniPrefab2.transform.localPosition.z);

            int indexNow = 0;
            for (int i = 0; i < 8; i++)
            {
                if (idtb.itemStats[currentMonsterIndex, i] != 0f)
                {
                    if (indexNow == 0)
                    {
                        miniPrefab2TextX.text = idtb.itemStats[currentMonsterIndex, i].ToString("F1");
                        miniPrefab2ImageX.texture = idtb.itemIcons[i];
                    }
                    else
                    {
                        miniPrefab2TextY.text = idtb.itemStats[currentMonsterIndex, i].ToString("F1");
                        miniPrefab2ImageY.texture = idtb.itemIcons[i];
                    }
                    indexNow++;
                }
            }
        }
        else
        {
            // Đưa vị trí của miniPrefab3 về vị trí local là x = 811, y = -471.1
            miniPrefab3.transform.localPosition = new Vector3(811f, -471.1f, miniPrefab3.transform.localPosition.z);
            // Đưa vị trí của miniPrefab2 về vị trí local là x = 812.1, y = -560.7
            miniPrefab2.transform.localPosition = new Vector3(812.1f, -560.7f, miniPrefab2.transform.localPosition.z);

            int indexNow = 0;
            for (int i = 0; i < 8; i++)
            {
                if (idtb.itemStats[currentMonsterIndex, i] != 0f)
                {
                    if (indexNow == 0)
                    {
                        miniPrefab3TextX.text = idtb.itemStats[currentMonsterIndex, i].ToString("F1");
                        miniPrefab3ImageX.texture = idtb.itemIcons[i];
                    }
                    else if (indexNow == 1)
                    {
                        miniPrefab3TextY.text = idtb.itemStats[currentMonsterIndex, i].ToString("F1");
                        miniPrefab3ImageY.texture = idtb.itemIcons[i];
                    }
                    else
                    {
                        miniPrefab3TextZ.text = idtb.itemStats[currentMonsterIndex, i].ToString("F1");
                        miniPrefab3ImageZ.texture = idtb.itemIcons[i];
                    }
                    indexNow++;
                }
            }
        }
    }

    public void findIndexfromTextures(Texture MonsterTextures)
    {
        for (int i = 1; i < dtb.itemsImage.Length; i++)
        {
            if (dtb.itemsImage[i] == MonsterTextures)
            {
                currentMonsterIndex = i;
                break;
            }
        }
    }

    public static string ToShortStringWithSuffix(int number)
    {
        if (number >= 1_000_000_000)
            return (number / 1_000_000_000f).ToString("0.00") + "B";
        else if (number >= 1_000_000)
            return (number / 1_000_000f).ToString("0.00") + "M";
        else // luôn gắn hậu tố K, kể cả khi nhỏ hơn 1000
            return (number / 1000f).ToString("0.00") + "K";
    }
}
