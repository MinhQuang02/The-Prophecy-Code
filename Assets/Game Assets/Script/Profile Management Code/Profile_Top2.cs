using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Profile_Top2 : MonoBehaviour
{
    public GameObject Database;
    public GameObject DatabaseCards;
    public GameObject DatabaseItems;
    public GameObject[] monster = new GameObject[6];
    public TextMeshProUGUI[] monsterName = new TextMeshProUGUI[6];
    public GameObject[] spell = new GameObject[6];
    public TextMeshProUGUI[] spellName = new TextMeshProUGUI[6];
    public GameObject[] item = new GameObject[4];
    public TextMeshProUGUI[] itemName = new TextMeshProUGUI[4];
    public Texture bgItem;

    int monsterPageNow = 1;
    int monsterPageMax;
    int spellPageNow = 1;
    int spellPageMax;
    int itemPageNow = 1;
    int itemPageMax;

    public TextMeshProUGUI monsterPage;
    public TextMeshProUGUI spellPage;

    public List<int> monsterDif = new List<int>();
    public List<int> spellDif = new List<int>();
    public List<int> itemDif = new List<int>();

    void Start()
    {
        loadImage();
    }

    public void loadImage()
    {
        monsterDif.Clear();
        spellDif.Clear();
        itemDif.Clear();
        CardsDatabase scriptTarget = DatabaseCards.GetComponent<CardsDatabase>();
        ItemsDatabase scriptTargetItems = DatabaseItems.GetComponent<ItemsDatabase>();
        for (int i = 1; i <= 107; i++)
        {
            if (scriptTarget.cardCollection[i] > 0)
            {
                if (i <= 67)
                {
                    monsterDif.Add(i);
                }
                else
                {
                    spellDif.Add(i);
                }
            }
        }
        for (int i = 1; i <= 23; i++)
        {
            if (scriptTargetItems.itemCollection[i] > 0)
            {
                itemDif.Add(i);
            }
        }

        monsterPageMax = (monsterDif.Count + 5) / 6;
        spellPageMax = (spellDif.Count + 5) / 6;
        itemPageMax = (itemDif.Count + 3) / 4;

        // Chỉnh lại số trang cho phần đánh số trang
        monsterPage.text = $"<{monsterPageNow}/{monsterPageMax}>";
        spellPage.text = $"<{spellPageNow}/{spellPageMax}>";

        for (int i = 0; i < 6; i++)
        {
            RawImage rawImg = monster[i].GetComponent<RawImage>();
            if (i < monsterDif.Count)
            {
                Database dtb = Database.GetComponent<Database>();
                rawImg.texture = dtb.cardsImage[monsterDif[i]];
                // Đặt màu của ô đó về bình thường
                rawImg.color = new Color(1, 1, 1, 1f); // Đặt lại màu về bình thường

                string fullName = scriptTarget.cardNamesSimplified[monsterDif[i]];

                // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                int spaceIndex = fullName.IndexOf(' ');
                string codePart = fullName.Substring(0, spaceIndex);
                string namePart = fullName.Substring(spaceIndex + 1);
                monsterName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
            }
            else
            {
                // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                rawImg.color = new Color(1, 1, 1, 0f);

                // Đổi tên thành "00. None of Card"
                monsterName[i].text = "00. <color=#DAC8B3>None of Card";
            }
        }

        for (int i = 0; i < 6; i++)
        {
            RawImage rawImg = spell[i].GetComponent<RawImage>();
            if (i < spellDif.Count)
            {
                Database dtb = Database.GetComponent<Database>();
                rawImg.texture = dtb.cardsImage[spellDif[i]];

                // Đặt màu của ô đó về bình thường
                rawImg.color = new Color(1, 1, 1, 1f); // Đặt lại màu về bình thường

                string fullName = scriptTarget.cardNamesSimplified[spellDif[i]];

                // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                int spaceIndex = fullName.IndexOf(' ');
                string codePart = fullName.Substring(0, spaceIndex);
                string namePart = fullName.Substring(spaceIndex + 1);
                spellName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
            }
            else
            {
                // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                rawImg.color = new Color(1, 1, 1, 0f);

                // Đổi tên thành "00. None of Card"
                spellName[i].text = "00. <color=#DAC8B3>None of Card";
            }
        }

        for (int i = 0; i < 4; i++)
        {
            RawImage rawImg = item[i].GetComponent<RawImage>();
            if (i < itemDif.Count)
            {
                Database dtb = Database.GetComponent<Database>();
                rawImg.texture = dtb.itemsImage[itemDif[i]];

                // Đặt tên cho item
                itemName[i].text = scriptTargetItems.ItemNamess[itemDif[i]];

            }
            else
            {
                // Nếu không có đủ item, làm màu của ô đó thành transparent
                rawImg.texture = bgItem;
            }
        }
    }

    public void turnLeftMonster()
    {
        if (monsterPageNow == 1)
        {
            return;
        }
        else
        {
            monsterPageNow--;
            for (int i = 0; i < 6; i++)
            {   
                int firstIndex = (monsterPageNow - 1) * 6 + i;
                RawImage rawImg = monster[i].GetComponent<RawImage>();
                if (firstIndex < monsterDif.Count)
                {
                    Database dtb = Database.GetComponent<Database>();
                    rawImg.texture = dtb.cardsImage[monsterDif[firstIndex]];
                    rawImg.color = new Color(1, 1, 1, 1f); // Đặt lại màu về bình thường

                    string fullName = DatabaseCards.GetComponent<CardsDatabase>().cardNamesSimplified[monsterDif[firstIndex]];
                    // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                    int spaceIndex = fullName.IndexOf(' ');
                    string codePart = fullName.Substring(0, spaceIndex);
                    string namePart = fullName.Substring(spaceIndex + 1);
                    monsterName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
                }
                else
                {
                    // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                    rawImg.color = new Color(1, 1, 1, 0f);

                    // Đổi tên thành "00. None of Card"
                    monsterName[i].text = "00. <color=#DAC8B3>None of Card";
                }
            }
        }
        monsterPage.text = $"<{monsterPageNow}/{monsterPageMax}>";
    }

    public void turnRightMonster()
    {
        if (monsterPageNow == monsterPageMax)
        {
            return;
        }
        else
        {
            monsterPageNow++;
            for (int i = 0; i < 6; i++)
            {
                int firstIndex = (monsterPageNow - 1) * 6 + i;
                RawImage rawImg = monster[i].GetComponent<RawImage>();
                if (firstIndex < monsterDif.Count)
                {
                    Database dtb = Database.GetComponent<Database>();
                    rawImg.texture = dtb.cardsImage[monsterDif[firstIndex]];
                    rawImg.color = new Color(1, 1, 1, 1f); // Đặt lại màu về bình thường

                    string fullName = DatabaseCards.GetComponent<CardsDatabase>().cardNamesSimplified[monsterDif[firstIndex]];
                    // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                    int spaceIndex = fullName.IndexOf(' ');
                    string codePart = fullName.Substring(0, spaceIndex);
                    string namePart = fullName.Substring(spaceIndex + 1);
                    monsterName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
                }
                else
                {
                    // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                    rawImg.color = new Color(1, 1, 1, 0f);

                    // Đổi tên thành "00. None of Card"
                    monsterName[i].text = "00. <color=#DAC8B3>None of Card";
                }
            }
        }
        monsterPage.text = $"<{monsterPageNow}/{monsterPageMax}>";
    }

    public void turnLeftSpell()
    {
        if (spellPageNow == 1)
        {
            return;
        }
        else
        {
            spellPageNow--;
            for (int i = 0; i < 6; i++)
            {
                int firstIndex = (spellPageNow - 1) * 6 + i;
                RawImage rawImg = spell[i].GetComponent<RawImage>();
                if (firstIndex < spellDif.Count)
                {
                    Database dtb = Database.GetComponent<Database>();
                    rawImg.texture = dtb.cardsImage[spellDif[firstIndex]];
                    rawImg.color = new Color(1, 1, 1, 1f); // Đặt lại màu về bình thường

                    string fullName = DatabaseCards.GetComponent<CardsDatabase>().cardNamesSimplified[spellDif[firstIndex]];
                    // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                    int spaceIndex = fullName.IndexOf(' ');
                    string codePart = fullName.Substring(0, spaceIndex);
                    string namePart = fullName.Substring(spaceIndex + 1);
                    spellName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
                }
                else
                {
                    // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                    rawImg.color = new Color(1, 1, 1, 0f);

                    // Đổi tên thành "00. None of Card" 
                    spellName[i].text = "00. <color=#DAC8B3>None of Card";
                }
            }
        }
        spellPage.text = $"<{spellPageNow}/{spellPageMax}>";
    }

    public void turnRightSpell()
    {
        if (spellPageNow == spellPageMax)
        {
            return;
        }
        else
        {
            spellPageNow++;
            for (int i = 0; i < 6; i++)
            {
                int firstIndex = (spellPageNow - 1) * 6 + i;
                RawImage rawImg = spell[i].GetComponent<RawImage>();
                if (firstIndex < spellDif.Count)
                {
                    Database dtb = Database.GetComponent<Database>();
                    rawImg.texture = dtb.cardsImage[spellDif[firstIndex]];
                    rawImg.color = new Color(1, 1, 1, 1f); // Đặt lại màu về bình thường

                    string fullName = DatabaseCards.GetComponent<CardsDatabase>().cardNamesSimplified[spellDif[firstIndex]];
                    // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                    int spaceIndex = fullName.IndexOf(' ');
                    string codePart = fullName.Substring(0, spaceIndex);
                    string namePart = fullName.Substring(spaceIndex + 1);
                    spellName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
                }
                else
                {
                    // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                    rawImg.color = new Color(1, 1, 1, 0f);

                    // Đổi tên thành "00. None of Card"
                    spellName[i].text = "00. <color=#DAC8B3>None of Card";
                }
            }
        }
        spellPage.text = $"<{spellPageNow}/{spellPageMax}>";
    }

    public void turnLeftItem()
    {
        if (itemPageNow == 1)
        {
            return;
        }
        else
        {
            itemPageNow--;
            for (int i = 0; i < 4; i++)
            {
                int firstIndex = (itemPageNow - 1) * 4 + i;
                RawImage rawImg = item[i].GetComponent<RawImage>();
                if (firstIndex < itemDif.Count)
                {
                    Database dtb = Database.GetComponent<Database>();
                    rawImg.texture = dtb.itemsImage[itemDif[firstIndex]];

                    // Đặt tên cho item
                    itemName[i].text = DatabaseItems.GetComponent<ItemsDatabase>().ItemNamess[itemDif[firstIndex]];
                }
                else
                {
                    // Nếu không có đủ item, làm màu của ô đó thành transparent
                    rawImg.texture = bgItem; // Đặt lại hình ảnh về hình nền mặc định
                }
            }
        }
    }

    public void turnRightItem()
    {
        if (itemPageNow == itemPageMax)
        {
            return;
        }
        else
        {
            itemPageNow++;
            for (int i = 0; i < 4; i++)
            {
                int firstIndex = (itemPageNow - 1) * 4 + i;
                RawImage rawImg = item[i].GetComponent<RawImage>();
                if (firstIndex < itemDif.Count)
                {
                    Database dtb = Database.GetComponent<Database>();
                    rawImg.texture = dtb.itemsImage[itemDif[firstIndex]];

                    // Đặt tên cho item
                    itemName[i].text = DatabaseItems.GetComponent<ItemsDatabase>().ItemNamess[itemDif[firstIndex]];
                }
                else
                {
                    // Nếu không có đủ item, làm màu của ô đó thành transparent
                    rawImg.texture = bgItem; // Đặt lại hình ảnh về hình nền mặc định
                }
            }
        }
    }
}
