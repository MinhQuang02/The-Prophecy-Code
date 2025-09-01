using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class SpellShopMiniManagement : MonoBehaviour
{
    public int currentMonsterIndex = 0;

    public RawImage ImageToChange;
    public TextMeshProUGUI remainToChange;
    public TextMeshProUGUI NameToChange;

    public Database dtb;
    public CardsDatabase cdtb;

    public GameObject MonsterMiniPrefab;

    List<List<int>> monsterList = new List<List<int>>()
    {
        new List<int>() { },
        new List<int> { 68, 88 },
        new List<int> { 69, 89 },
        new List<int> { 70, 90 },
        new List<int> { 71, 91 },
        new List<int> { 72, 92 },
        new List<int> { 73, 93 },
        new List<int> { 74, 94 },
        new List<int> { 75, 95 },
        new List<int> { 76, 96 },
        new List<int> { 77, 97 },
        new List<int> { 78, 98 },
        new List<int> { 79, 99 },
        new List<int> { 80, 100 },
        new List<int> { 81, 101 },
        new List<int> { 82, 102 },
        new List<int> { 83, 103 },
        new List<int> { 84, 104 },
        new List<int> { 85, 105 },
        new List<int> { 86, 106 },
        new List<int> { 87, 107 },
    };

    public void remainChange(Texture MonsterTextures)
    {
        // Đưa vị trí của MonsterMiniPrefab tới vị trí local là x = 2776, y = 1570.2
        MonsterMiniPrefab.transform.localPosition = new Vector3(2776f, 1570.2f, MonsterMiniPrefab.transform.localPosition.z);
        findIndexfromTextures(MonsterTextures);
        ImageToChange.texture = MonsterTextures;
        NameToChange.text = cdtb.cardNamesSimplified[currentMonsterIndex];
        remainToChange.text = ToShortStringWithSuffix(cdtb.temo[currentMonsterIndex]);
    }

    public void turnLeft()
    {
        for (int i = 1; i < monsterList.Count; i++) // Bắt đầu từ 1 để bỏ qua list rỗng đầu tiên
        {
            List<int> group = monsterList[i];
            int index = group.IndexOf(currentMonsterIndex);
            if (index != -1)
            {
                // Nếu cardNumber là phần tử đầu tiên trong group
                if (index == 0)
                    currentMonsterIndex = group[group.Count - 1]; // Trả về phần tử cuối
                else
                    currentMonsterIndex = group[index - 1]; // Trả về phần tử bên trái
                break;
            }
        }

        ImageToChange.texture = dtb.cardsImage[currentMonsterIndex];
        NameToChange.text = cdtb.cardNamesSimplified[currentMonsterIndex];
        remainToChange.text = ToShortStringWithSuffix(cdtb.temo[currentMonsterIndex]);
    }

    public void turnRight()
    {
        for (int i = 1; i < monsterList.Count; i++) // Bắt đầu từ 1 để bỏ qua list rỗng đầu tiên
        {
            List<int> group = monsterList[i];
            int index = group.IndexOf(currentMonsterIndex);
            if (index != -1)
            {
                // Nếu cardNumber là phần tử cuối cùng trong group
                if (index == group.Count - 1)
                    currentMonsterIndex = group[0]; // Trả về phần tử đầu
                else
                    currentMonsterIndex = group[index + 1]; // Trả về phần tử bên phải
                break;
            }
        }
        ImageToChange.texture = dtb.cardsImage[currentMonsterIndex];
        NameToChange.text = cdtb.cardNamesSimplified[currentMonsterIndex];
        remainToChange.text = ToShortStringWithSuffix(cdtb.temo[currentMonsterIndex]);
    }

    public void findIndexfromTextures(Texture MonsterTextures)
    {
        for (int i = 1; i < dtb.cardsImage.Length; i++)
        {
            if (dtb.cardsImage[i] == MonsterTextures)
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
