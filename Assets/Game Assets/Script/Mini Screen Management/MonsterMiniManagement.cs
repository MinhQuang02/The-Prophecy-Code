using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class MonsterMiniManagement : MonoBehaviour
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
        new List<int> { 1, 21, 22 },                 // AZRAKAR
        new List<int> { 2, 23, 24, 25, 26 },         // MALVETH
        new List<int> { 3, 27, 28 },                 // DRAVOKH
        new List<int> { 4, 29, 30 },                 // XELRATH
        new List<int> { 5, 31, 32 },                 // UMBRAXIS
        new List<int> { 6, 33, 34 },                 // VELMORA
        new List<int> { 7, 35, 36 },                 // THORNEUS
        new List<int> { 8, 37, 38 },                 // NYZZOR
        new List<int> { 9, 39, 40, 41, 42 },         // KHALRETH
        new List<int> { 10, 43 },                    // MORDHANE
        new List<int> { 11, 44, 45 },                // ZARVOK
        new List<int> { 12, 46 },                    // ESHKARIEL
        new List<int> { 13, 47, 48, 49, 50 },        // DAEMORA
        new List<int> { 14, 51, 52, 53 },            // NIHRAZEL
        new List<int> { 15, 54, 55, 56 },            // VARNOKH
        new List<int> { 16, 57, 58 },                // ASHVAIL
        new List<int> { 17, 59, 60 },                // NOCTHERON
        new List<int> { 18, 61, 62, 63 },            // KELZATH
        new List<int> { 19, 64, 65 },                // MORVYNN
        new List<int> { 20, 66, 67 },                // RHAZUL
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
        remainToChange.text = "COLLECTION: " + cdtb.cardCollection[currentMonsterIndex].ToString();

        if (currentMonsterIndex > 20 && currentMonsterIndex < 68)
        {
            if (cdtb.cardCollection[currentMonsterIndex] == 1)
            {
                remainToChange.text = "OWNED: YES";
            }
            else
            {
                remainToChange.text = "OWNED: NO";
            }
        }    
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
        remainToChange.text = "COLLECTION: " + cdtb.cardCollection[currentMonsterIndex].ToString();

        if (currentMonsterIndex > 20 && currentMonsterIndex < 68)
        {
            if (cdtb.cardCollection[currentMonsterIndex] == 1)
            {
                remainToChange.text = "OWNED: YES";
            }
            else
            {
                remainToChange.text = "OWNED: NO";
            }
        }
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
        remainToChange.text = "COLLECTION: " + cdtb.cardCollection[currentMonsterIndex].ToString();
        if (currentMonsterIndex > 20 && currentMonsterIndex < 68)
        {
            if (cdtb.cardCollection[currentMonsterIndex] == 1)
            {
                remainToChange.text = "OWNED: YES";
            }
            else
            {
                remainToChange.text = "OWNED: NO";
            }
        }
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
}
