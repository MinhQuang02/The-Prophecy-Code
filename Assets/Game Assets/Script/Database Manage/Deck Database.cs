using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class DeckDatabase : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int[,] deckCardIDs = new int[11, 36];
    // Ở giá trị đầu là giá trị đánh dấu cho bộ bài đó có đang được dùng hay chưa được mua... : 1 là đang sở hữu. 0 là chưa sở hữu.
    public int currentDeck = 10; // Đánh số từ 0 tới 10 // 10 đại diện cho deck khởi đầu khi mở màn hình trò chơi và không thể dùng để thi đấu
    public int numberOfCardsInDeck = 0; 
    public int numberOfItemsInDeck = 0;

    public GameObject database;
    public GameObject[] ImageCards = new GameObject[10];
    public GameObject[] ImageItems = new GameObject[5];
    public int pageNow = 1;
    public int pageMax = 1;

    public CardsDatabase cdtb; // Tham chiếu tới CardsDatabase để lấy thông tin về các lá bài
    public ItemsDatabase idtb; // Tham chiếu tới ItemsDatabase để lấy thông tin về các item

    public RawImage[] monsterImage = new RawImage[10];
    public List<int> monsterUsed;
    public RawImage[] monsterImageBG = new RawImage[10];
    public RawImage[] spellImage = new RawImage[10];
    public List<int> spellUsed;
    public RawImage[] spellImageBG = new RawImage[10];
    public List<int> itemUsed;
    public RawImage[] itemImage = new RawImage[10];
    

    public List<Vector2Int> monsterDif = new List<Vector2Int>();
    public List<Vector2Int> spellDif = new List<Vector2Int>();
    public List<Vector2Int> itemDif = new List<Vector2Int>();

    public int monsterPageNow = 1;
    public int monsterPageMax = 1;
    public int spellPageNow = 1;
    public int spellPageMax = 1;
    public int itemPageNow = 1;
    public int itemPageMax = 1;

    public TextMeshProUGUI monsterPage;
    public TextMeshProUGUI[] monsterName = new TextMeshProUGUI[10];
    public TextMeshProUGUI[] monsterRemain = new TextMeshProUGUI[10];
    public TextMeshProUGUI spellPage;
    public TextMeshProUGUI[] spellName = new TextMeshProUGUI[10];
    public TextMeshProUGUI[] spellRemain = new TextMeshProUGUI[10];
    public TextMeshProUGUI itemPage;
    public TextMeshProUGUI[] itemName = new TextMeshProUGUI[10];
    public TextMeshProUGUI[] itemRemain = new TextMeshProUGUI[10];

    public Texture bgMonster1;
    public Texture bgMonster2;
    public Texture bgSpell1;
    public Texture bgSpell2;
    public Texture bgItem;

    int mainPageMonster = 1;
    int mainPageSpell = 1;
    int mainPageItem = 1;

    public TMP_Dropdown dropdown;
    public TMP_Dropdown dropdown2;

    public PlayDatabase pdtb;
    public XpDatabase xpDatabase;

    public TextMeshProUGUI[] buttonText1 = new TextMeshProUGUI[10];
    public TextMeshProUGUI[] buttonText2 = new TextMeshProUGUI[10];

    public TextMeshProUGUI deckMonsterText1;
    public TextMeshProUGUI deckSpellText1;
    public TextMeshProUGUI deckItemText1;
    public TextMeshProUGUI deckValorText1;

    public TextMeshProUGUI deckMonsterText2;
    public TextMeshProUGUI deckSpellText2;
    public TextMeshProUGUI deckItemText2;
    public TextMeshProUGUI deckValorText2;

    public TextMeshProUGUI deckMonsterText3;
    public TextMeshProUGUI deckSpellText3;
    public TextMeshProUGUI deckItemText3;
    public TextMeshProUGUI deckValorText3;

    public TextMeshProUGUI deckMonsterText4;
    public TextMeshProUGUI deckSpellText4;
    public TextMeshProUGUI deckItemText4;
    public TextMeshProUGUI deckValorText4;

    public TextMeshProUGUI playMonsterText;
    public TextMeshProUGUI playSpellText;
    public TextMeshProUGUI playItemText;
    public TextMeshProUGUI playValorText;

    public NotificationManage notificationManage;

    void Start()
    {
        LoadDeckDataFromPlayerPrefs();
        DisplayImageOfThatDeck();
        prepareMonster();
        prepareSpell();
        prepareItem();
        loadMonsterDifInctdv();
        loadSpellDifInctdv();
    }

    public void SaveAllDecksToPlayerPrefs()
    {
        for (int deckIndex = 0; deckIndex < 10; deckIndex++)
        {
            List<string> cardIDs = new List<string>();

            for (int cardIndex = 0; cardIndex < 36; cardIndex++)
            {
                cardIDs.Add(deckCardIDs[deckIndex, cardIndex].ToString());
            }

            string deckData = string.Join("|", cardIDs);
            PlayerPrefs.SetString($"deck_{deckIndex}", deckData);
        }

        PlayerPrefs.Save();
    }


    public void ResetDropdown()
    {
        dropdown.value = 0; // Đặt về mục đầu tiên
        dropdown.RefreshShownValue(); // Cập nhật lại giao diện hiển thị
    }

    public void ResetDropdown2()
    {
        dropdown2.value = 0; // Đặt về mục đầu tiên
        dropdown2.RefreshShownValue(); // Cập nhật lại giao diện hiển thị
    }


    public void prepareMonster()
    {
        monsterDif.Clear();
        for (int i = 1; i <= 20; i++)
        {
            monsterDif.Add(new Vector2Int(i, cdtb.cardCollection[i]));
        }
        for (int i = 0; i < 10; i++)
        {
            monsterImageBG[i].texture = bgMonster1; // Đặt hình nền cho các ô bài
        }
        mainPageMonster = 1; // Đặt lại trang chính của monster
    }

    public void prepareMonster2()
    {
        monsterDif.Clear();
        for (int i = 21; i <= 67; i++)
        {
            monsterDif.Add(new Vector2Int(i, cdtb.cardCollection[i]));
        }
        for (int i = 0; i < 10; i++)
        {
            monsterImageBG[i].texture = bgMonster2; // Đặt hình nền cho các ô bài
        }
        mainPageMonster = 2;
    }

    public void manageDropdownMonster(int value)
    {
        if (value == 0)
        {
            if (mainPageMonster == 1 || mainPageMonster == 3 || mainPageMonster == 5)
            {
                prepareMonster();
                loadMonsterDifInctdv();
            }
            else if (mainPageMonster == 2 || mainPageMonster == 4 || mainPageMonster == 6)
            {
                prepareMonster2();
                loadMonsterDifInctdv();
            }
        }
        else if (value == 1)
        {
            prepareMonster3();
            loadMonsterDifInctdv();
        }
        else if (value == 2)
        {
            prepareMonster4();
            loadMonsterDifInctdv();
        }
    }

    public void prepareMonster3()
    {   
        monsterDif.Clear();
        if (mainPageMonster == 1 || mainPageMonster == 3 || mainPageMonster == 5)
        {
            for (int i = 1; i <= 20; i++)
            {
                if (cdtb.cardCollection[i] > 0)
                {
                    monsterDif.Add(new Vector2Int(i, cdtb.cardCollection[i]));
                }
            }
            mainPageMonster = 3;
        }
        else
        {
            for (int i = 21; i <= 67; i++)
            {
                if (cdtb.cardCollection[i] > 0)
                {
                    monsterDif.Add(new Vector2Int(i, cdtb.cardCollection[i]));
                }
            }
            mainPageMonster = 4;
        }
    }

    public void prepareMonster4()
    {
        monsterDif.Clear();
        if (mainPageMonster == 1 || mainPageMonster == 3 || mainPageMonster == 5)
        {
            for (int i = 1; i <= 20; i++)
            {
                if (cdtb.cardCollection[i] == 0)
                {
                    monsterDif.Add(new Vector2Int(i, cdtb.cardCollection[i]));
                }
            }
            mainPageMonster = 5;
        }
        else
        {
            for (int i = 21; i <= 67; i++)
            {
                if (cdtb.cardCollection[i] == 0)
                {
                    monsterDif.Add(new Vector2Int(i, cdtb.cardCollection[i]));
                }
            }
            mainPageMonster = 6;
        }
    }


    public void prepareSpell()
    {
        spellDif.Clear();
        for (int i = 68; i <= 87; i++)
        {
            spellDif.Add(new Vector2Int(i, cdtb.cardCollection[i]));
        }
        for (int i = 0; i < 10; i++)
        {
            spellImageBG[i].texture = bgSpell1; // Đặt hình nền cho các ô bài
        }
        mainPageSpell = 1; // Đặt lại trang chính của spell
    }

    public void prepareSpell2()
    {
        spellDif.Clear();
        for (int i = 88; i <= 107; i++)
        {
            spellDif.Add(new Vector2Int(i, cdtb.cardCollection[i]));
        }
        for (int i = 0; i < 10; i++)
        {
            spellImageBG[i].texture = bgSpell2; // Đặt hình nền cho các ô bài
        }
        mainPageSpell = 2; // Đặt lại trang chính của spell
    }

    public void manageDropdownSpell(int value)
    {
        if (value == 0)
        {
            if (mainPageSpell == 1 || mainPageSpell == 3 || mainPageSpell == 5)
            {
                prepareSpell();
                loadSpellDifInctdv();
            }
            else if (mainPageSpell == 2 || mainPageSpell == 4 || mainPageSpell == 6)
            {
                prepareSpell2();
                loadSpellDifInctdv();
            }
        }
        else if (value == 1)
        {
            prepareSpell3();
            loadSpellDifInctdv();
        }
        else if (value == 2)
        {
            prepareSpell4();
            loadSpellDifInctdv();
        }
    }

    public void prepareSpell3()
    {
        spellDif.Clear();
        if (mainPageSpell == 1 || mainPageSpell == 3 || mainPageSpell == 5)
        {
            for (int i = 68; i <= 87; i++)
            {
                if (cdtb.cardCollection[i] > 0)
                {
                    spellDif.Add(new Vector2Int(i, cdtb.cardCollection[i]));
                }
            }
            mainPageSpell = 3;
        }
        else
        {
            for (int i = 88; i <= 107; i++)
            {
                if (cdtb.cardCollection[i] > 0)
                {
                    spellDif.Add(new Vector2Int(i, cdtb.cardCollection[i]));
                }
            }
            mainPageSpell = 4;
        }
    }

    public void prepareSpell4()
    {
        spellDif.Clear();
        if (mainPageSpell == 1 || mainPageSpell == 3 || mainPageSpell == 5)
        {
            for (int i = 68; i <= 87; i++)
            {
                if (cdtb.cardCollection[i] == 0)
                {
                    spellDif.Add(new Vector2Int(i, cdtb.cardCollection[i]));
                }
            }
            mainPageSpell = 5;
        }
        else
        {
            for (int i = 88; i <= 107; i++)
            {
                if (cdtb.cardCollection[i] == 0)
                {
                    spellDif.Add(new Vector2Int(i, cdtb.cardCollection[i]));
                }
            }
            mainPageSpell = 6;
        }
    }

    public void prepareItem()
    {
        itemDif.Clear();
        for (int i = 1; i <= 23; i++)
        {
            itemDif.Add(new Vector2Int(i, idtb.itemCollection[i]));
        }
        itemPageNow = 1; // Bắt đầu từ trang 1
        itemPageMax = (itemDif.Count + 9) / 10; // 10 cards per page
        if (itemPageMax == 0) itemPageMax = 1; // Ensure at least one page
        itemPage.text = $"<{itemPageNow}/{itemPageMax}>";
        for (int i = 0; i < 10; i++)
        {
            if (i < itemDif.Count)
            {
                Database dtb = database.GetComponent<Database>();
                itemImage[i].texture = dtb.itemsImage[itemDif[i].x];

                int cnt = 0;
                for (int j = 31; j < 36; j++)
                {
                    if (deckCardIDs[currentDeck, j] == itemDif[i].x)
                    {
                        cnt++;
                    }
                }
                itemUsed.Add(itemDif[i].y - cnt);

                string fullName = idtb.ItemNamess[itemDif[i].x];
                // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                int spaceIndex = fullName.IndexOf(' ');
                string codePart = fullName.Substring(0, spaceIndex);
                string namePart = fullName.Substring(spaceIndex + 1);
                itemName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
                itemRemain[i].text = "Remain: " + itemUsed[itemUsed.Count - 1] + "/" + itemDif[i].y;
            }
            else
            {
                // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                itemImage[i].texture = bgItem;
                // Đổi tên thành "00. None of Card"
                itemName[i].text = "00. <color=#DAC8B3>None of Card";
                itemRemain[i].text = "Remain: None"; // Đổi tên thành "Remain: None"
            }
        }
        mainPageItem = 1; // Đặt lại trang chính của item
    }

    public void prepareItemMini()
    {
        itemPageNow = 1; // Bắt đầu từ trang 1
        itemPageMax = (itemDif.Count + 9) / 10; // 10 cards per page
        if (itemPageMax == 0) itemPageMax = 1; // Ensure at least one page
        itemPage.text = $"<{itemPageNow}/{itemPageMax}>";
        for (int i = 0; i < 10; i++)
        {
            if (i < itemDif.Count)
            {
                Database dtb = database.GetComponent<Database>();
                itemImage[i].texture = dtb.itemsImage[itemDif[i].x];

                int cnt = 0;
                for (int j = 31; j < 36; j++)
                {
                    if (deckCardIDs[currentDeck, j] == itemDif[i].x)
                    {
                        cnt++;
                    }
                }
                itemUsed.Add(itemDif[i].y - cnt);

                string fullName = idtb.ItemNamess[itemDif[i].x];
                // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                int spaceIndex = fullName.IndexOf(' ');
                string codePart = fullName.Substring(0, spaceIndex);
                string namePart = fullName.Substring(spaceIndex + 1);
                itemName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
                itemRemain[i].text = "Remain: " + itemUsed[itemUsed.Count - 1] + "/" + itemDif[i].y;
            }
            else
            {
                // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                itemImage[i].texture = bgItem;
                // Đổi tên thành "00. None of Card"
                itemName[i].text = "00. <color=#DAC8B3>None of Card";
                itemRemain[i].text = "Remain: None"; // Đổi tên thành "Remain: None"
            }
        }
    }

    public void manageItem(int Page)
    {
        if (Page == 0)
        {
            prepareItem();
        }
        else if (Page == 1)
        {
            itemDif.Clear();
            for (int i = 1; i <= 23; i++)
            {
                if (idtb.itemCollection[i] > 0)
                {
                    itemDif.Add(new Vector2Int(i, idtb.itemCollection[i]));
                }
            }
            itemPageNow = 1; // Bắt đầu từ trang 1
            itemPageMax = (itemDif.Count + 9) / 10; // 10 cards per page
            if (itemPageMax == 0) itemPageMax = 1; // Ensure at least one page
            itemPage.text = $"<{itemPageNow}/{itemPageMax}>";
            for (int i = 0; i < 10; i++)
            {
                if (i < itemDif.Count)
                {
                    Database dtb = database.GetComponent<Database>();
                    itemImage[i].texture = dtb.itemsImage[itemDif[i].x];

                    int cnt = 0;
                    for (int j = 31; j < 36; j++)
                    {
                        if (deckCardIDs[currentDeck, j] == itemDif[i].x)
                        {
                            cnt++;
                        }
                    }
                    itemUsed.Add(itemDif[i].y - cnt);


                    string fullName = idtb.ItemNamess[itemDif[i].x];
                    // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                    int spaceIndex = fullName.IndexOf(' ');
                    string codePart = fullName.Substring(0, spaceIndex);
                    string namePart = fullName.Substring(spaceIndex + 1);
                    itemName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
                    itemRemain[i].text = "Remain: " + itemUsed[itemUsed.Count - 1] + "/" + itemDif[i].y;
                }
                else
                {
                    // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                    itemImage[i].texture = bgItem;
                    // Đổi tên thành "00. None of Card"
                    itemName[i].text = "00. <color=#DAC8B3>None of Card";
                    itemRemain[i].text = "Remain: None"; // Đổi tên thành "Remain: None"
                }
            }
            mainPageItem = 2;
        }
        else if (Page == 2)
        {
            itemDif.Clear();
            for (int i = 1; i <= 23; i++)
            {
                if (idtb.itemCollection[i] == 0)
                {
                    itemDif.Add(new Vector2Int(i, idtb.itemCollection[i]));
                }
            }
            itemPageNow = 1; // Bắt đầu từ trang 1
            itemPageMax = (itemDif.Count + 9) / 10; // 10 cards per page
            if (itemPageMax == 0) itemPageMax = 1; // Ensure at least one page
            itemPage.text = $"<{itemPageNow}/{itemPageMax}>";
            for (int i = 0; i < 10; i++)
            {
                if (i < itemDif.Count)
                {
                    Database dtb = database.GetComponent<Database>();
                    itemImage[i].texture = dtb.itemsImage[itemDif[i].x];

                    int cnt = 0;
                    for (int j = 31; j < 36; j++)
                    {
                        if (deckCardIDs[currentDeck, j] == itemDif[i].x)
                        {
                            cnt++;
                        }
                    }
                    itemUsed.Add(itemDif[i].y - cnt);

                    string fullName = idtb.ItemNamess[itemDif[i].x];
                    // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                    int spaceIndex = fullName.IndexOf(' ');
                    string codePart = fullName.Substring(0, spaceIndex);
                    string namePart = fullName.Substring(spaceIndex + 1);
                    itemName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
                    itemRemain[i].text = "Remain: " + itemUsed[itemUsed.Count - 1] + "/" + itemDif[i].y;
                }
                else
                {
                    // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                    itemImage[i].texture = bgItem;
                    // Đổi tên thành "00. None of Card"
                    itemName[i].text = "00. <color=#DAC8B3>None of Card";
                    itemRemain[i].text = "Remain: None"; // Đổi tên thành "Remain: None"
                }
            }
            mainPageItem = 3;
        }
        
    }

    public void loadMonsterDifInctdv()
    {
        monsterPageNow = 1; // Bắt đầu từ trang 1
        monsterPageMax = (monsterDif.Count + 9) / 10; // 10 cards per page
        if (monsterPageMax == 0) monsterPageMax = 1; // Ensure at least one page
        monsterPage.text = $"<{monsterPageNow}/{monsterPageMax}>";
        monsterUsed.Clear();
        for (int i = 0; i < 10; i++)
        {
            if (i < monsterDif.Count)
            {
                Database dtb = database.GetComponent<Database>();
                monsterImage[i].texture = dtb.cardsImage[monsterDif[i].x];

                // Đặt lại mà thành white
                monsterImage[i].color = new Color(1, 1, 1, 1f);
                int cnt = 0;
                
                for (int j = 1; j < 6; j++)
                {
                    if (deckCardIDs[currentDeck, j] == monsterDif[i].x)
                    {
                        cnt++;
                    }
                }
                monsterUsed.Add(monsterDif[i].y - cnt);
                string fullName = cdtb.cardNamesSimplified[monsterDif[i].x];

                // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                int spaceIndex = fullName.IndexOf(' ');
                string codePart = fullName.Substring(0, spaceIndex);
                string namePart = fullName.Substring(spaceIndex + 1);
                monsterName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
                monsterRemain[i].text = "Remain: " + monsterUsed[monsterUsed.Count - 1] + "/" + monsterDif[i].y;
                if (monsterDif[i].x > 20 && monsterDif[i].x < 68)
                {
                    if (monsterDif[i].y == 1)
                    {
                        monsterRemain[i].text = "Owned: Yes";
                    }
                    else
                    {
                        monsterRemain[i].text = "Owned: No";
                    } 
                    
                }
            }
            else
            {
                // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                monsterImage[i].color = new Color(1, 1, 1, 0f);

                // Đổi tên thành "00. None of Card"
                monsterName[i].text = "00. <color=#DAC8B3>None of Card";
                monsterRemain[i].text = "Remain: None";
            }
        }
    }

    public void loadSpellDifInctdv()
    {
        spellPageNow = 1; // Bắt đầu từ trang 1
        spellPageMax = (spellDif.Count + 9) / 10; // 10 cards per page
        if (spellPageMax == 0) spellPageMax = 1; // Ensure at least one page
        spellPage.text = $"<{spellPageNow}/{spellPageMax}>";
        spellUsed.Clear();
        for (int i = 0; i < 10; i++)
        {
            if (i < spellDif.Count)
            {
                Database dtb = database.GetComponent<Database>();
                spellImage[i].texture = dtb.cardsImage[spellDif[i].x];

                // Đặt lại mà thành white
                spellImage[i].color = new Color(1, 1, 1, 1f);
                int cnt = 0;

                for (int j = 6; j < 31; j++)
                {
                    if (deckCardIDs[currentDeck, j] == spellDif[i].x)
                    {
                        cnt++;
                    }
                }
                spellUsed.Add(spellDif[i].y - cnt);

                string fullName = cdtb.cardNamesSimplified[spellDif[i].x];
                // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                int spaceIndex = fullName.IndexOf(' ');
                string codePart = fullName.Substring(0, spaceIndex);
                string namePart = fullName.Substring(spaceIndex + 1);
                spellName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
                spellRemain[i].text = "Remain: " + spellUsed[spellUsed.Count - 1] + "/" + spellDif[i].y;
            }
            else
            {
                // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                spellImage[i].color = new Color(1, 1, 1, 0f);
                // Đổi tên thành "00. None of Card"
                spellName[i].text = "00. <color=#DAC8B3>None of Card";
                spellRemain[i].text = "Remain: None";
            }
        }
    }

    public void checkToLoadMonster()
    {
        if (mainPageMonster == 1)
        {
            prepareMonster();
        }
        else if (mainPageMonster == 2)
        {
            prepareMonster2();
        }
        if (mainPageMonster == 3)
        {
            prepareMonster3();
        }
        else if (mainPageMonster == 4)
        {
            prepareMonster3();
        }
        else if (mainPageMonster == 5)
        {
            prepareMonster4();
        }
        else if (mainPageMonster == 6)
        {
            prepareMonster4();
        }
    }

    public void checkToLoadSpell()
    {
        if (mainPageSpell == 1)
        {
            prepareSpell();
        }
        else if (mainPageSpell == 2)
        {
            prepareSpell2();
        }
        if (mainPageSpell == 3)
        {
            prepareSpell3();
        }
        else if (mainPageSpell == 4)
        {
            prepareSpell3();
        }
        else if (mainPageSpell == 5)
        {
            prepareSpell4();
        }
        else if (mainPageSpell == 6)
        {
            prepareSpell4();
        }
    }

    public void makeMonsterTransparent()
    {
        monsterDif.Clear();
        loadMonsterDifInctdv();
    }

    public void makeSpellTransparent()
    {
        spellDif.Clear();
        loadSpellDifInctdv();
    }

    public void makeItemTransparent()
    {
        itemDif.Clear();
        itemPageNow = 1; // Bắt đầu từ trang 1
        itemPageMax = (itemDif.Count + 9) / 10; // 10 cards per page
        if (itemPageMax == 0) itemPageMax = 1; // Ensure at least one page
        itemPage.text = $"<{itemPageNow}/{itemPageMax}>";
        for (int i = 0; i < 10; i++)
        {
            if (i < itemDif.Count)
            {
                Database dtb = database.GetComponent<Database>();
                itemImage[i].texture = dtb.itemsImage[itemDif[i].x];
                int cnt = 0;
                for (int j = 31; j < 36; j++)
                {
                    if (deckCardIDs[currentDeck, j] == itemDif[i].x)
                    {
                        cnt++;
                    }
                }
                itemUsed.Add(itemDif[i].y - cnt);


                string fullName = idtb.ItemNamess[itemDif[i].x];
                // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                int spaceIndex = fullName.IndexOf(' ');
                string codePart = fullName.Substring(0, spaceIndex);
                string namePart = fullName.Substring(spaceIndex + 1);
                itemName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
                itemRemain[i].text = "Remain: " + itemUsed[itemUsed.Count - 1] + "/" + itemDif[i].y;
            }
            else
            {
                // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                itemImage[i].texture = bgItem;
                // Đổi tên thành "00. None of Card"
                itemName[i].text = "00. <color=#DAC8B3>None of Card";
                itemRemain[i].text = "Remain: None"; // Đổi tên thành "Remain: None"
            }
        }
    }

    public void manageTheItem()
    {
        if (mainPageItem == 1)
        {
            prepareItem();
        }
        else if (mainPageItem == 2)
        {
            itemDif.Clear();
            for (int i = 1; i <= 23; i++)
            {
                if (idtb.itemCollection[i] > 0)
                {
                    itemDif.Add(new Vector2Int(i, idtb.itemCollection[i]));
                }
            }
            itemPageNow = 1; // Bắt đầu từ trang 1
            itemPageMax = (itemDif.Count + 9) / 10; // 10 cards per page
            if (itemPageMax == 0) itemPageMax = 1; // Ensure at least one page
            itemPage.text = $"<{itemPageNow}/{itemPageMax}>";
            for (int i = 0; i < 10; i++)
            {
                if (i < itemDif.Count)
                {
                    Database dtb = database.GetComponent<Database>();
                    itemImage[i].texture = dtb.itemsImage[itemDif[i].x];
                    int cnt = 0;
                    for (int j = 31; j < 36; j++)
                    {
                        if (deckCardIDs[currentDeck, j] == itemDif[i].x)
                        {
                            cnt++;
                        }
                    }
                    itemUsed.Add(itemDif[i].y - cnt);

                    string fullName = idtb.ItemNamess[itemDif[i].x];
                    // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                    int spaceIndex = fullName.IndexOf(' ');
                    string codePart = fullName.Substring(0, spaceIndex);
                    string namePart = fullName.Substring(spaceIndex + 1);
                    itemName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
                    itemRemain[i].text = "Remain: " + itemUsed[itemUsed.Count - 1] + "/" + itemDif[i].y;
                }
                else
                {
                    // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                    itemImage[i].texture = bgItem;
                    // Đổi tên thành "00. None of Card"
                    itemName[i].text = "00. <color=#DAC8B3>None of Card";
                    itemRemain[i].text = "Remain: None"; // Đổi tên thành "Remain: None"
                }
            }
        }
        else if (mainPageItem == 3)
        {
            itemDif.Clear();
            for (int i = 1; i <= 23; i++)
            {
                if (idtb.itemCollection[i] == 0)
                {
                    itemDif.Add(new Vector2Int(i, idtb.itemCollection[i]));
                }
            }
            itemPageNow = 1; // Bắt đầu từ trang 1
            itemPageMax = (itemDif.Count + 9) / 10; // 10 cards per page
            if (itemPageMax == 0) itemPageMax = 1; // Ensure at least one page
            itemPage.text = $"<{itemPageNow}/{itemPageMax}>";
            for (int i = 0; i < 10; i++)
            {
                if (i < itemDif.Count)
                {
                    Database dtb = database.GetComponent<Database>();
                    itemImage[i].texture = dtb.itemsImage[itemDif[i].x];

                    int cnt = 0;
                    for (int j = 31; j < 36; j++)
                    {
                        if (deckCardIDs[currentDeck, j] == itemDif[i].x)
                        {
                            cnt++;
                        }
                    }
                    itemUsed.Add(itemDif[i].y - cnt);

                    string fullName = idtb.ItemNamess[itemDif[i].x];
                    // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                    int spaceIndex = fullName.IndexOf(' ');
                    string codePart = fullName.Substring(0, spaceIndex);
                    string namePart = fullName.Substring(spaceIndex + 1);
                    itemName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
                    itemRemain[i].text = "Remain: " + itemUsed[itemUsed.Count - 1] + "/" + itemDif[i].y;
                }
                else
                {
                    // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                    itemImage[i].texture = bgItem;
                    // Đổi tên thành "00. None of Card"
                    itemName[i].text = "00. <color=#DAC8B3>None of Card";
                    itemRemain[i].text = "Remain: None"; // Đổi tên thành "Remain: None"
                }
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
            monsterUsed.Clear(); // Xóa danh sách monsterUsed để cập nhật lại số lượng sử dụng
            monsterPageNow--;
            for (int i = 0; i < 10; i++)
            {
                int firstIndex = (monsterPageNow - 1) * 10 + i;
                if (firstIndex < monsterDif.Count)
                {
                    Database dtb = database.GetComponent<Database>();
                    monsterImage[i].texture = dtb.cardsImage[monsterDif[firstIndex].x];

                    // Đặt lại mà thành white
                    monsterImage[i].color = new Color(1, 1, 1, 1f);
                    int cnt = 0;

                    for (int j = 1; j < 6; j++)
                    {
                        if (deckCardIDs[currentDeck, j] == monsterDif[firstIndex].x)
                        {
                            cnt++;
                        }
                    }
                    monsterUsed.Add(monsterDif[firstIndex].y - cnt);

                    string fullName = cdtb.cardNamesSimplified[monsterDif[firstIndex].x];
                    // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                    int spaceIndex = fullName.IndexOf(' ');
                    string codePart = fullName.Substring(0, spaceIndex);
                    string namePart = fullName.Substring(spaceIndex + 1);
                    monsterName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
                    monsterRemain[i].text = "Remain: " + monsterUsed[monsterUsed.Count - 1] + "/" + monsterDif[firstIndex].y;
                    if (monsterDif[firstIndex].x > 20 && monsterDif[firstIndex].x < 68)
                    {
                        if (monsterDif[firstIndex].y == 1)
                        {
                            monsterRemain[i].text = "Owned: Yes";
                        }
                        else
                        {
                            monsterRemain[i].text = "Owned: No";
                        }

                    }
                }
                else
                {
                    // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                    monsterImage[i].color = new Color(1, 1, 1, 0f);
                    // Đổi tên thành "00. None of Card"
                    monsterName[i].text = "00. <color=#DAC8B3>None of Card";
                    monsterRemain[i].text = "Remain: None";
                }
            }
            monsterPage.text = $"<{monsterPageNow}/{monsterPageMax}>";
        }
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
            monsterUsed.Clear(); // Xóa danh sách monsterUsed để cập nhật lại số lượng sử dụng
            for (int i = 0; i < 10; i++)
            {
                int firstIndex = (monsterPageNow - 1) * 10 + i;
                if (firstIndex < monsterDif.Count)
                {
                    Database dtb = database.GetComponent<Database>();
                    monsterImage[i].texture = dtb.cardsImage[monsterDif[firstIndex].x];
                    // Đặt lại mà thành white
                    monsterImage[i].color = new Color(1, 1, 1, 1f);
                    int cnt = 0;

                    for (int j = 1; j < 6; j++)
                    {
                        if (deckCardIDs[currentDeck, j] == monsterDif[firstIndex].x)
                        {
                            cnt++;
                        }
                    }
                    monsterUsed.Add(monsterDif[firstIndex].y - cnt);
                    string fullName = cdtb.cardNamesSimplified[monsterDif[firstIndex].x];

                    // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                    int spaceIndex = fullName.IndexOf(' ');
                    string codePart = fullName.Substring(0, spaceIndex);
                    string namePart = fullName.Substring(spaceIndex + 1);
                    monsterName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
                    monsterRemain[i].text = "Remain: " + monsterUsed[monsterUsed.Count - 1] + "/" + monsterDif[firstIndex].y;
                    if (monsterDif[firstIndex].x > 20 && monsterDif[firstIndex].x < 68)
                    {
                        if (monsterDif[firstIndex].y == 1)
                        {
                            monsterRemain[i].text = "Owned: Yes";
                        }
                        else
                        {
                            monsterRemain[i].text = "Owned: No";
                        }

                    }
                }
                else
                {
                    // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                    monsterImage[i].color = new Color(1, 1, 1, 0f);
                    // Đổi tên thành "00. None of Card"
                    monsterName[i].text = "00. <color=#DAC8B3>None of Card";
                    monsterRemain[i].text = "Remain: None";
                }
            }
            monsterPage.text = $"<{monsterPageNow}/{monsterPageMax}>";
        }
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
            spellUsed.Clear(); // Xóa danh sách spellUsed để cập nhật lại số lượng sử dụng
            for (int i = 0; i < 10; i++)
            {
                int firstIndex = (spellPageNow - 1) * 10 + i;
                if (firstIndex < spellDif.Count)
                {
                    Database dtb = database.GetComponent<Database>();
                    spellImage[i].texture = dtb.cardsImage[spellDif[firstIndex].x];
                    // Đặt lại mà thành white
                    spellImage[i].color = new Color(1, 1, 1, 1f);
                    int cnt = 0;
                    for (int j = 6; j < 31; j++)
                    {
                        if (deckCardIDs[currentDeck, j] == spellDif[firstIndex].x)
                        {
                            cnt++;
                        }
                    }
                    spellUsed.Add(spellDif[firstIndex].y - cnt);

                    string fullName = cdtb.cardNamesSimplified[spellDif[firstIndex].x];
                    // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                    int spaceIndex = fullName.IndexOf(' ');
                    string codePart = fullName.Substring(0, spaceIndex);
                    string namePart = fullName.Substring(spaceIndex + 1);
                    spellName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
                    spellRemain[i].text = "Remain: " + spellUsed[spellUsed.Count - 1] + "/" + spellDif[firstIndex].y;
                }
                else
                {
                    // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                    spellImage[i].color = new Color(1, 1, 1, 0f);
                    // Đổi tên thành "00. None of Card"
                    spellName[i].text = "00. <color=#DAC8B3>None of Card";
                    spellRemain[i].text = "Remain: None";
                }
            }
            spellPage.text = $"<{spellPageNow}/{spellPageMax}>";
        }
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
            spellUsed.Clear(); // Xóa danh sách spellUsed để cập nhật lại số lượng sử dụng
            for (int i = 0; i < 10; i++)
            {
                int firstIndex = (spellPageNow - 1) * 10 + i;
                if (firstIndex < spellDif.Count)
                {
                    Database dtb = database.GetComponent<Database>();
                    spellImage[i].texture = dtb.cardsImage[spellDif[firstIndex].x];
                    // Đặt lại mà thành white
                    spellImage[i].color = new Color(1, 1, 1, 1f);
                    int cnt = 0;
                    for (int j = 6; j < 31; j++)
                    {
                        if (deckCardIDs[currentDeck, j] == spellDif[firstIndex].x)
                        {
                            cnt++;
                        }
                    }
                    spellUsed.Add(spellDif[firstIndex].y - cnt);
                    string fullName = cdtb.cardNamesSimplified[spellDif[firstIndex].x];
                    // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                    int spaceIndex = fullName.IndexOf(' ');
                    string codePart = fullName.Substring(0, spaceIndex);
                    string namePart = fullName.Substring(spaceIndex + 1);
                    spellName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
                    spellRemain[i].text = "Remain: " + spellUsed[spellUsed.Count - 1] + "/" + spellDif[firstIndex].y;
                }
                else
                {
                    // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                    spellImage[i].color = new Color(1, 1, 1, 0f);
                    // Đổi tên thành "00. None of Card"
                    spellName[i].text = "00. <color=#DAC8B3>None of Card";
                    spellRemain[i].text = "Remain: None";
                }
            }
            spellPage.text = $"<{spellPageNow}/{spellPageMax}>";
        }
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
            itemUsed.Clear(); // Xóa danh sách itemUsed để cập nhật lại số lượng sử dụng
            for (int i = 0; i < 10; i++)
            {
                int firstIndex = (itemPageNow - 1) * 10 + i;
                if (firstIndex < itemDif.Count)
                {
                    Database dtb = database.GetComponent<Database>();
                    itemImage[i].texture = dtb.itemsImage[itemDif[firstIndex].x];

                    int cnt = 0;
                    for (int j = 31; j < 36; j++)
                    {
                        if (deckCardIDs[currentDeck, j] == itemDif[firstIndex].x)
                        {
                            cnt++;
                        }
                    }
                    itemUsed.Add(itemDif[firstIndex].y - cnt);
                    string fullName = idtb.ItemNamess[itemDif[firstIndex].x];
                    // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                    int spaceIndex = fullName.IndexOf(' ');
                    string codePart = fullName.Substring(0, spaceIndex);
                    string namePart = fullName.Substring(spaceIndex + 1);
                    itemName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
                    itemRemain[i].text = "Remain: " + itemUsed[itemUsed.Count - 1] + "/" + itemDif[firstIndex].y;
                }
                else
                {
                    // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                    itemImage[i].texture = bgItem;
                    // Đổi tên thành "00. None of Card"
                    itemName[i].text = "00. <color=#DAC8B3>None of Card";
                    itemRemain[i].text = "Remain: None"; // Đổi tên thành "Remain: None"
                }
            }
            itemPage.text = $"<{itemPageNow}/{itemPageMax}>";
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
            itemUsed.Clear(); // Xóa danh sách itemUsed để cập nhật lại số lượng sử dụng
            for (int i = 0; i < 10; i++)
            {
                int firstIndex = (itemPageNow - 1) * 10 + i;
                if (firstIndex < itemDif.Count)
                {
                    Database dtb = database.GetComponent<Database>();
                    itemImage[i].texture = dtb.itemsImage[itemDif[firstIndex].x];
                    int cnt = 0;
                    for (int j = 31; j < 36; j++)
                    {
                        if (deckCardIDs[currentDeck, j] == itemDif[firstIndex].x)
                        {
                            cnt++;
                        }
                    }
                    itemUsed.Add(itemDif[firstIndex].y - cnt);
                    string fullName = idtb.ItemNamess[itemDif[firstIndex].x];
                    // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                    int spaceIndex = fullName.IndexOf(' ');
                    string codePart = fullName.Substring(0, spaceIndex);
                    string namePart = fullName.Substring(spaceIndex + 1);
                    itemName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
                    itemRemain[i].text = "Remain: " + itemUsed[itemUsed.Count - 1] + "/" + itemDif[firstIndex].y;
                }
                else
                {
                    // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                    itemImage[i].texture = bgItem;
                    // Đổi tên thành "00. None of Card"
                    itemName[i].text = "00. <color=#DAC8B3>None of Card";
                    itemRemain[i].text = "Remain: None"; // Đổi tên thành "Remain: None"
                }
            }
            itemPage.text = $"<{itemPageNow}/{itemPageMax}>";
        }
    }

    void LoadDeckDataFromPlayerPrefs()
    {
        for (int deckIndex = 0; deckIndex < 10; deckIndex++)
        {
            string key = "deck_" + deckIndex;
            string dataString = PlayerPrefs.GetString(key, "");

            string[] splitValues = dataString.Split('|');

            for (int i = 0; i < splitValues.Length && i < 36; i++)
            {
                int.TryParse(splitValues[i], out deckCardIDs[deckIndex, i]);
            }

            if (deckCardIDs[deckIndex, 0] == 1)
            {
                buttonText1[deckIndex].text = "EQUIP"; // Set button text for empty deck
                buttonText2[deckIndex].text = "EQUIP"; // Set button text for empty deck
            }
            else
            {
                buttonText1[deckIndex].text = "UNLOCK"; // Set button text for non-empty deck
                buttonText2[deckIndex].text = "UNLOCK"; // Set button text for non-empty deck
            }
        }
    }

    void DisplayImageOfThatDeck()
    {
        // count page max and number of cards in deck
        int monster = 0, spell = 0;
        numberOfCardsInDeck = 0;
        for (int i = 1; i < 31; i++)
        {
            if (deckCardIDs[currentDeck, i] == 0)
            {
                break;
            }
            if (deckCardIDs[currentDeck, i] <= 20) // Monster cards
            {
                monster++;
            }
            else
            {
                spell++;
            }
            numberOfCardsInDeck++;
        }
        pageMax = (numberOfCardsInDeck + 9) / 10; // 10 cards per page
        pageNow = 1; // Start from page 1
        if (pageMax == 0) pageMax = 1; // Ensure at least one page
        pdtb.pageMax = pageMax; // Update the page max in PlayerDeckDatabase
        pdtb.pageNow = pageNow; // Update the current page in PlayerDeckDatabase

        // Gán hình ảnh cho các lá bài  
        for (int i = 0; i < 10; i++)
        {
            RawImage rawImg = ImageCards[i].GetComponent<RawImage>();
            if (i < numberOfCardsInDeck)
            {
                Database dtb = database.GetComponent<Database>();
                rawImg.texture = dtb.cardsImage[deckCardIDs[currentDeck, i + 1]];
                rawImg.color = new Color(1, 1, 1, 1f); // Đặt lại màu về bình thường

                pdtb.cardsImage[i].texture = dtb.cardsImage[deckCardIDs[currentDeck, i + 1]];
                pdtb.cardsImage[i].color = new Color(1, 1, 1, 1f); // Đặt lại màu về bình thường

                string fullName = cdtb.cardNamesSimplified[deckCardIDs[currentDeck, i + 1]];

                // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                int spaceIndex = fullName.IndexOf(' ');
                string codePart = fullName.Substring(0, spaceIndex);
                string namePart = fullName.Substring(spaceIndex + 1);
                pdtb.CardName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";

                int cardID = deckCardIDs[currentDeck, i + 1];
                int cardCount = cdtb.cardCollection[cardID];
                pdtb.CardRemain[i].text = "COLLECTION: " + cardCount.ToString();

            }
            else
            {
                // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                rawImg.color = new Color(1, 1, 1, 0f);

                pdtb.cardsImage[i].color = new Color(1, 1, 1, 0f); // Đặt lại màu về transparent

                pdtb.CardName[i].text = "00. <color=#DAC8B3>None of Card"; // Đổi tên thành "00. None of Card"
                pdtb.CardRemain[i].text = "COLLECTION: None"; // Đổi tên thành "COLLECTION: None"
            }
        }

        // count number of items in deck
        numberOfItemsInDeck = 0;
        float[] itemStatsCurrent = new float[8];
        for (int i = 0; i < 5; i++)
        {
            if (deckCardIDs[currentDeck, i + 31] == 0)
            {
                break;
            }
            for (int j = 0; j < 8; j++)
            {
                itemStatsCurrent[j] += idtb.itemStats[deckCardIDs[currentDeck, i + 31], j];
            }
            numberOfItemsInDeck++;
        }
        xpDatabase.ProcessItemStats(itemStatsCurrent);

        // Gán hình ảnh cho các item
        for (int i = 0; i < 5; i++)
        {
            RawImage rawImg = ImageItems[i].GetComponent<RawImage>();
            if (i < numberOfItemsInDeck)
            {
                Database dtb = database.GetComponent<Database>();
                rawImg.texture = dtb.itemsImage[deckCardIDs[currentDeck, i + 31]];

                pdtb.itemsImage[i].texture = dtb.itemsImage[deckCardIDs[currentDeck, i + 31]];
            }
            else
            {
                // Nếu không có đủ item, làm màu của ô đó thành transparent
                rawImg.texture = bgItem;
                pdtb.itemsImage[i].texture = bgItem;
            }
        }

        // Cập nhật số lượng quái, phép thuật và item
        UpdateMonsterCount(monster, deckMonsterText1);
        UpdateMonsterCount(spell, deckSpellText1);
        UpdateMonsterCount(numberOfItemsInDeck, deckItemText1);
        UpdateCounts(monster, spell, numberOfItemsInDeck, deckValorText1);

        UpdateMonsterCount(monster, deckMonsterText2);
        UpdateMonsterCount(spell, deckSpellText2);
        UpdateMonsterCount(numberOfItemsInDeck, deckItemText2);
        UpdateCounts(monster, spell, numberOfItemsInDeck, deckValorText2);

        UpdateMonsterCount(monster, deckMonsterText3);
        UpdateMonsterCount(spell, deckSpellText3);
        UpdateMonsterCount(numberOfItemsInDeck, deckItemText3);
        UpdateCounts(monster, spell, numberOfItemsInDeck, deckValorText3);

        UpdateMonsterCount(monster, deckMonsterText4);
        UpdateMonsterCount(spell, deckSpellText4);
        UpdateMonsterCount(numberOfItemsInDeck, deckItemText4);
        UpdateCounts(monster, spell, numberOfItemsInDeck, deckValorText4);

        UpdateMonsterCount(monster, playMonsterText);
        UpdateMonsterCount(spell, playSpellText);
        UpdateMonsterCount(numberOfItemsInDeck, playItemText);
        UpdateCounts(monster, spell, numberOfItemsInDeck, playValorText);
    }

    public void UpdateMonsterCount(int monster, TextMeshProUGUI monsterText)
    {
        string originalText = monsterText.text;

        // Tìm vị trí dấu '/'
        int slashIndex = originalText.IndexOf('/');

        // Lấy phần đằng sau dấu '/' (tổng quái)
        string total = originalText.Substring(slashIndex + 1);

        // Gán lại chuỗi mới với số quái hiện tại
        monsterText.text = $"{monster}/{total}";
    }

    public void UpdateCounts(int monster, int spell, int item, TextMeshProUGUI countText)
    {
        if (countText == null) return;

        countText.text = $"{monster} - {spell} - {item}";
    }

    public void turnLeft()
    {
        if (pageNow == 1)
        {
            return;
        }
        else
        {
            pageNow--;
            for (int i = 0; i < 10; i++)
            {
                int firstIndex = (pageNow - 1) * 10 + i + 1;
                RawImage rawImg = ImageCards[i].GetComponent<RawImage>();
                if (firstIndex - 1 < numberOfCardsInDeck)
                {
                    Database dtb = database.GetComponent<Database>();
                    rawImg.texture = dtb.cardsImage[deckCardIDs[currentDeck, firstIndex]];
                    rawImg.color = new Color(1, 1, 1, 1f); // Đặt lại màu về bình thường
                }
                else
                {
                    // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                    rawImg.color = new Color(1, 1, 1, 0f);
                }
            }
        }
    }

    public void turnRight()
    {
        if (pageNow == pageMax)
        {
            return;
        }
        else
        {
            pageNow++;
            for (int i = 0; i < 10; i++)
            {
                int firstIndex = (pageNow - 1) * 10 + i + 1;
                RawImage rawImg = ImageCards[i].GetComponent<RawImage>();
                if (firstIndex - 1 < numberOfCardsInDeck)
                {
                    Database dtb = database.GetComponent<Database>();
                    rawImg.texture = dtb.cardsImage[deckCardIDs[currentDeck, firstIndex]];
                    rawImg.color = new Color(1, 1, 1, 1f); // Đặt lại màu về bình thường
                }
                else
                {
                    // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                    rawImg.color = new Color(1, 1, 1, 0f);
                }
            }
        }
    }

    public void reserDeck()
    {
        // Đưa từ số 1 cho tới số 35 về 0
        for (int i = 1; i < 36; i++)
        {
            deckCardIDs[currentDeck, i] = 0;
        }
        numberOfCardsInDeck = 0;
        numberOfItemsInDeck = 0;
        pageMax = 1;
        pdtb.pageMax = 1; // Reset the page max in PlayerDeckDatabase
        pageNow = 1;
        pdtb.pageNow = 1; // Reset the page number in PlayerDeckDatabase
        DisplayImageOfThatDeck();
        loadMonsterDifInctdv();
        loadSpellDifInctdv();
    }

    public void changeDeck(int deckIndex)
    {
        if (deckCardIDs[deckIndex, 0] == 0)
        {
            // Nếu bộ bài chưa được mua, không cho phép chuyển sang
            notificationManage.changeMessage("Card purchasing is not available in this demo. It will be included in the official release. Thank you for your patience!\n— beethoria");
            // Gọi hàm cho người dùng có thể mua và thay đổi số nếu như người dùng mua rồi
            return;
        }
        if (currentDeck != 10)
        {
            buttonText1[currentDeck].text = "EQUIP"; // Set button text for previous deck
            buttonText2[currentDeck].text = "EQUIP"; // Set button text for previous deck
        }
        if (deckIndex == currentDeck)
        {
            currentDeck = 10;
        }
        else
        {
            currentDeck = deckIndex;
            buttonText1[currentDeck].text = "EQUIPPED"; // Set button text for previous deck
            buttonText2[currentDeck].text = "EQUIPPED"; // Set button text for previous deck
        }    
        pageNow = 1;
        pdtb.pageNow = 1; // Reset the page number in PlayerDeckDatabase
        numberOfCardsInDeck = 0;
        numberOfItemsInDeck = 0;
        DisplayImageOfThatDeck();
    }

    public void inserMonstertCardToDeck(int location)
    {
        if (currentDeck == 10)
        {
            notificationManage.changeMessage("You haven’t selected a deck yet. To add this monster card, please choose a deck from your collection first.");
            return;
        }
        
        if (monsterUsed[location] > 0)
        {
            int firstIndex = (monsterPageNow - 1) * 10 + location;
            if (monsterDif[firstIndex].x > 20 && monsterDif[firstIndex].x < 68)
            {
                notificationManage.changeMessage("Monsters categorized as part of the \"Evolved\" group are not eligible for inclusion in any deck.");
                return;
            }
            for (int j = 1; j < 6; j++)
            {
                if ((deckCardIDs[currentDeck, j] == 0) || (deckCardIDs[currentDeck, j] > 20))
                {
                    monsterUsed[location]--;
                    deckCardIDs[currentDeck, numberOfCardsInDeck + 1] = monsterDif[firstIndex].x;
                    SortDeckRow(currentDeck, 1, 30);
                    break;
                }
            }
            DisplayImageOfThatDeck();
            turnRight();
            turnRight();
            monsterRemain[location].text = "Remain: " + monsterUsed[location] + "/" + monsterDif[firstIndex].y;
        }
        else
        {
            notificationManage.changeMessage("You’ve filled all available monster card slots in your deck. Please remove one before adding another.");
        }
    }

    public void inserSpellCardToDeck(int location)
    {
        if (currentDeck == 10)
        {
            notificationManage.changeMessage("You haven’t selected a deck yet. To add this spell card, please choose a deck from your collection first.");
            return;
        }
        if (spellUsed[location] > 0)
        {
            int firstIndex = (spellPageNow - 1) * 10 + location;
            int count = 0;
            for (int j = 1; j < 31; j++)
            {
                if (deckCardIDs[currentDeck, j] > 20)
                {
                    count++;
                }
            }
            if (count < 25)
            {
                spellUsed[location]--;
                deckCardIDs[currentDeck, numberOfCardsInDeck + 1] = spellDif[firstIndex].x;
                SortDeckRow(currentDeck, 1, 30);

            }
            DisplayImageOfThatDeck();
            turnRight();
            turnRight();
            spellRemain[location].text = "Remain: " + spellUsed[location] + "/" + spellDif[firstIndex].y;
        }
        else
        {
            notificationManage.changeMessage("You’ve filled all available spell card slots in your deck. Please remove one before adding another.");
        }
    }

    public void inserItemToDeck(int location)
    {
        if (currentDeck == 10)
        {
            notificationManage.changeMessage("You haven’t selected a deck yet. To add this item, please choose a deck from your collection first.");
            return;
        }

        if (itemUsed[location] > 0)
        {
            int firstIndex = (itemPageNow - 1) * 10 + location;
            for (int j = 31; j < 36; j++)
            {
                if (deckCardIDs[currentDeck, j] == 0)
                {
                    itemUsed[location]--;
                    deckCardIDs[currentDeck, j] = itemDif[firstIndex].x;
                    SortDeckRow(currentDeck, 31, 35);
                    break;
                }
            }
            DisplayImageOfThatDeck();
            itemRemain[location].text = "Remain: " + itemUsed[location] + "/" + itemDif[firstIndex].y;
        }
        else
        {
            notificationManage.changeMessage("You’ve filled all available item slots in your deck. Please remove one before adding another.");
        }
    }

    public void delCardinDeck(int firstCard)
    {   
        
        int num = deckCardIDs[currentDeck, firstCard + 1];
        deckCardIDs[currentDeck, firstCard + 1] = 0;
        SortDeckRow(currentDeck, 1, 30); // Sắp xếp lại các lá bài từ cột 1 đến 30
        int turnRightCard = pageNow - 1;
        DisplayImageOfThatDeck();
        if (num < 21)
        {
            int turnRightCount = monsterPageNow - 1; // Số lần cần lật sang phải
            loadMonsterDifInctdv();
            for (int i = 0; i < turnRightCount; i++)
            {
               turnRightMonster();
            }
        }
        else
        {
            int turnRightCount = spellPageNow - 1; // Số lần cần lật sang phải
            loadSpellDifInctdv();
            for (int i = 0; i < turnRightCount; i++)
            {
                turnRightSpell();
            }
        }
        for (int i = 0; i < turnRightCard; i++)
        {
            turnRight();
        }
    }

    public void delIteminDeck(int location)
    {
        int turnRightCount = itemPageNow - 1; // Số lần cần lật sang phải
        deckCardIDs[currentDeck, location + 31] = 0; // Xóa item khỏi vị trí
        SortDeckRow(currentDeck, 31, 35); // Sắp xếp lại các item từ cột 31 đến 35
        DisplayImageOfThatDeck();
        prepareItemMini();
        for (int i = 0; i < turnRightCount; i++)
        {
            turnRightItem();
        }
    }

    void SortDeckRow(int currentDeck, int j1, int j2)
    {
        List<int> positives = new List<int>();
        int zeroCount = 0;

        // Bước 1: Duyệt qua các phần tử từ cột j1 đến j2 trên dòng currentDeck
        for (int j = j1; j <= j2; j++)
        {
            int value = deckCardIDs[currentDeck, j];
            if (value > 0)
                positives.Add(value);
            else
                zeroCount++;
        }

        // Bước 2: Sắp xếp các số dương tăng dần
        positives.Sort();

        // Bước 3: Gán lại vào mảng, đầu là số dương, sau là các số 0
        int index = j1;
        foreach (int val in positives)
        {
            deckCardIDs[currentDeck, index++] = val;
        }
        for (int k = 0; k < zeroCount; k++)
        {
            deckCardIDs[currentDeck, index++] = 0;
        }
    }
}
