using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;


public class ShopDatabase : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int[] buyingCards = new int[100];
    public int[] buyingItems = new int[100];
    public int numberOfCardsInDeck = 0;
    public int numberOfItemsInDeck = 0;

    public GameObject database;
    public GameObject[] ImageCards = new GameObject[10];
    public GameObject[] ImageItems = new GameObject[5];
    public int pageNowforCards = 1;
    public int pageMaxforCards = 1;
    public int pageNowforItems = 1;
    public int pageMaxforItems = 1;

    public CardsDatabase cdtb; // Tham chiếu tới CardsDatabase để lấy thông tin về các lá bài
    public ItemsDatabase idtb; // Tham chiếu tới ItemsDatabase để lấy thông tin về các item

    public RawImage[] monsterImage = new RawImage[12];
    public RawImage[] monsterImageBG = new RawImage[12];
    public RawImage[] spellImage = new RawImage[12];
    public RawImage[] spellImageBG = new RawImage[12];
    public RawImage[] itemImage = new RawImage[12];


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
    public TextMeshProUGUI[] monsterName = new TextMeshProUGUI[12];
    public TextMeshProUGUI[] monsterRemain = new TextMeshProUGUI[12];
    public TextMeshProUGUI spellPage;
    public TextMeshProUGUI[] spellName = new TextMeshProUGUI[12];
    public TextMeshProUGUI[] spellRemain = new TextMeshProUGUI[12];
    public TextMeshProUGUI itemPage;
    public TextMeshProUGUI[] itemName = new TextMeshProUGUI[12];
    public TextMeshProUGUI[] itemRemain = new TextMeshProUGUI[12];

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

    public int purple = 1500;
    public TextMeshProUGUI purpleText;
    public int blue = 200;
    public TextMeshProUGUI blueText;
    public int gold = 2500;
    public TextMeshProUGUI goldText;

    public TextMeshProUGUI deckMonsterText1;
    public TextMeshProUGUI deckSpellText1;
    public TextMeshProUGUI deckItemText1;
    public TextMeshProUGUI deckValorText1;

    int purpleBuy = 0;
    int blueBuy = 0;
    int goldBuy = 0;
    public TextMeshProUGUI purpleTextBuy;
    public TextMeshProUGUI blueTextBuy;
    public TextMeshProUGUI goldTextBuy;
    public TextMeshProUGUI purpleTextBuy1;
    public TextMeshProUGUI blueTextBuy1;
    public TextMeshProUGUI goldTextBuy1;

    public NotificationManage notificationManage;
    public GameObject shopConfirmManage;
    public GameObject shopConfirmManage_Random;
    public TextMeshProUGUI questions;

    public DeckDatabase ddtb;
    public Profile_Top2 pt2;

    public MonsterMiniManagement monsterMiniManagement;
    public SpellMiniManagement spellMiniManagement;
    public ItemMiniManagement itemMiniManagement;

    void Start()
    {
        for (int i = 0; i < 108; i++)
        {
            cdtb.cardPrice[i] = cdtb.temo[i]; // Khởi tạo giá của các lá bài
        }

        gold = PlayerPrefs.GetInt("gold"); // Lấy số vàng từ PlayerPrefs
        purple = PlayerPrefs.GetInt("purple"); // Lấy số purple từ PlayerPrefs
        blue = PlayerPrefs.GetInt("blue"); // Lấy số blue từ PlayerPrefs

        goldText.text = ToShortStringWithSuffix(gold);
        purpleText.text = ToShortStringWithSuffix(purple);
        blueText.text = ToShortStringWithSuffix(blue);

        DisplayImageOfThatDeck();
        prepareMonster();
        prepareSpell();
        prepareItem();
        loadMonsterDifInctdv();
        loadSpellDifInctdv();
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
            monsterDif.Add(new Vector2Int(i, cdtb.cardPrice[i]));
        }
        for (int i = 0; i < 12; i++)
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
            monsterDif.Add(new Vector2Int(i, cdtb.cardPrice[i]));
        }
        for (int i = 0; i < 12; i++)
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
                    monsterDif.Add(new Vector2Int(i, cdtb.cardPrice[i]));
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
                    monsterDif.Add(new Vector2Int(i, cdtb.cardPrice[i]));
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
                    monsterDif.Add(new Vector2Int(i, cdtb.cardPrice[i]));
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
                    monsterDif.Add(new Vector2Int(i, cdtb.cardPrice[i]));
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
            spellDif.Add(new Vector2Int(i, cdtb.cardPrice[i]));
        }
        for (int i = 0; i < 12; i++)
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
            spellDif.Add(new Vector2Int(i, cdtb.cardPrice[i]));
        }
        for (int i = 0; i < 12; i++)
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
                    spellDif.Add(new Vector2Int(i, cdtb.cardPrice[i]));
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
                    spellDif.Add(new Vector2Int(i, cdtb.cardPrice[i]));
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
                    spellDif.Add(new Vector2Int(i, cdtb.cardPrice[i]));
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
                    spellDif.Add(new Vector2Int(i, cdtb.cardPrice[i]));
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
            itemDif.Add(new Vector2Int(i, idtb.itemPrice[i]));
        }
        itemPageNow = 1; // Bắt đầu từ trang 1
        itemPageMax = (itemDif.Count + 11) / 12; // 10 cards per page
        if (itemPageMax == 0) itemPageMax = 1; // Ensure at least one page
        itemPage.text = $"<{itemPageNow}/{itemPageMax}>";
        for (int i = 0; i < 12; i++)
        {
            if (i < itemDif.Count)
            {
                Database dtb = database.GetComponent<Database>();
                itemImage[i].texture = dtb.itemsImage[itemDif[i].x];

                string fullName = idtb.ItemNamess[itemDif[i].x];
                // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                int spaceIndex = fullName.IndexOf(' ');
                string codePart = fullName.Substring(0, spaceIndex);
                string namePart = fullName.Substring(spaceIndex + 1);
                itemName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
                itemRemain[i].text = ToShortStringWithSuffix(itemDif[i].y);
            }
            else
            {
                // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                itemImage[i].texture = bgItem;
                // Đổi tên thành "00. None of Card"
                itemName[i].text = "00. <color=#DAC8B3>None of Card";
                itemRemain[i].text = "None"; // Đổi tên thành "Remain: None"
            }
        }
        mainPageItem = 1; // Đặt lại trang chính của item
    }

    public void prepareItemMini()
    {
        itemPageNow = 1; // Bắt đầu từ trang 1
        itemPageMax = (itemDif.Count + 11) / 12; // 10 cards per page
        if (itemPageMax == 0) itemPageMax = 1; // Ensure at least one page
        itemPage.text = $"<{itemPageNow}/{itemPageMax}>";
        for (int i = 0; i < 12; i++)
        {
            if (i < itemDif.Count)
            {
                Database dtb = database.GetComponent<Database>();
                itemImage[i].texture = dtb.itemsImage[itemDif[i].x];

                string fullName = idtb.ItemNamess[itemDif[i].x];
                // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                int spaceIndex = fullName.IndexOf(' ');
                string codePart = fullName.Substring(0, spaceIndex);
                string namePart = fullName.Substring(spaceIndex + 1);
                itemName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
                itemRemain[i].text = ToShortStringWithSuffix(itemDif[i].y);
            }
            else
            {
                // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                itemImage[i].texture = bgItem;
                // Đổi tên thành "00. None of Card"
                itemName[i].text = "00. <color=#DAC8B3>None of Card";
                itemRemain[i].text = "None"; // Đổi tên thành "Remain: None"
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
                    itemDif.Add(new Vector2Int(i, idtb.itemPrice[i]));
                }
            }
            itemPageNow = 1; // Bắt đầu từ trang 1
            itemPageMax = (itemDif.Count + 11) / 12; // 10 cards per page
            if (itemPageMax == 0) itemPageMax = 1; // Ensure at least one page
            itemPage.text = $"<{itemPageNow}/{itemPageMax}>";
            for (int i = 0; i < 12; i++)
            {
                if (i < itemDif.Count)
                {
                    Database dtb = database.GetComponent<Database>();
                    itemImage[i].texture = dtb.itemsImage[itemDif[i].x];

                    string fullName = idtb.ItemNamess[itemDif[i].x];
                    // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                    int spaceIndex = fullName.IndexOf(' ');
                    string codePart = fullName.Substring(0, spaceIndex);
                    string namePart = fullName.Substring(spaceIndex + 1);
                    itemName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
                    itemRemain[i].text = ToShortStringWithSuffix(itemDif[i].y);
                }
                else
                {
                    // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                    itemImage[i].texture = bgItem;
                    // Đổi tên thành "00. None of Card"
                    itemName[i].text = "00. <color=#DAC8B3>None of Card";
                    itemRemain[i].text = "None"; // Đổi tên thành "Remain: None"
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
            itemPageMax = (itemDif.Count + 11) / 12; // 10 cards per page
            if (itemPageMax == 0) itemPageMax = 1; // Ensure at least one page
            itemPage.text = $"<{itemPageNow}/{itemPageMax}>";
            for (int i = 0; i < 12; i++)
            {
                if (i < itemDif.Count)
                {
                    Database dtb = database.GetComponent<Database>();
                    itemImage[i].texture = dtb.itemsImage[itemDif[i].x];

                    string fullName = idtb.ItemNamess[itemDif[i].x];
                    // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                    int spaceIndex = fullName.IndexOf(' ');
                    string codePart = fullName.Substring(0, spaceIndex);
                    string namePart = fullName.Substring(spaceIndex + 1);
                    itemName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
                    itemRemain[i].text = ToShortStringWithSuffix(itemDif[i].y);
                }
                else
                {
                    // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                    itemImage[i].texture = bgItem;
                    // Đổi tên thành "00. None of Card"
                    itemName[i].text = "00. <color=#DAC8B3>None of Card";
                    itemRemain[i].text = "None"; // Đổi tên thành "Remain: None"
                }
            }
            mainPageItem = 3;
        }

    }

    public void loadMonsterDifInctdv()
    {
        monsterPageNow = 1; // Bắt đầu từ trang 1
        monsterPageMax = (monsterDif.Count + 11) / 12; // 10 cards per page
        if (monsterPageMax == 0) monsterPageMax = 1; // Ensure at least one page
        monsterPage.text = $"<{monsterPageNow}/{monsterPageMax}>";
        for (int i = 0; i < 12; i++)
        {
            if (i < monsterDif.Count)
            {
                Database dtb = database.GetComponent<Database>();
                monsterImage[i].texture = dtb.cardsImage[monsterDif[i].x];

                // Đặt lại mà thành white
                monsterImage[i].color = new Color(1, 1, 1, 1f);
                string fullName = cdtb.cardNamesSimplified[monsterDif[i].x];

                // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                int spaceIndex = fullName.IndexOf(' ');
                string codePart = fullName.Substring(0, spaceIndex);
                string namePart = fullName.Substring(spaceIndex + 1);
                monsterName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
                monsterRemain[i].text = ToShortStringWithSuffix(monsterDif[i].y);
            }
            else
            {
                // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                monsterImage[i].color = new Color(1, 1, 1, 0f);

                // Đổi tên thành "00. None of Card"
                monsterName[i].text = "00. <color=#DAC8B3>None of Card";
                monsterRemain[i].text = "None";
            }
        }
    }

    public void loadSpellDifInctdv()
    {
        spellPageNow = 1; // Bắt đầu từ trang 1
        spellPageMax = (spellDif.Count + 11) / 12; // 10 cards per page
        if (spellPageMax == 0) spellPageMax = 1; // Ensure at least one page
        spellPage.text = $"<{spellPageNow}/{spellPageMax}>";
        for (int i = 0; i < 12; i++)
        {
            if (i < spellDif.Count)
            {
                Database dtb = database.GetComponent<Database>();
                spellImage[i].texture = dtb.cardsImage[spellDif[i].x];

                // Đặt lại mà thành white
                spellImage[i].color = new Color(1, 1, 1, 1f);
                string fullName = cdtb.cardNamesSimplified[spellDif[i].x];
                // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                int spaceIndex = fullName.IndexOf(' ');
                string codePart = fullName.Substring(0, spaceIndex);
                string namePart = fullName.Substring(spaceIndex + 1);
                spellName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
                spellRemain[i].text = ToShortStringWithSuffix(spellDif[i].y);
            }
            else
            {
                // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                spellImage[i].color = new Color(1, 1, 1, 0f);
                // Đổi tên thành "00. None of Card"
                spellName[i].text = "00. <color=#DAC8B3>None of Card";
                spellRemain[i].text = "None";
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
        itemPageMax = (itemDif.Count + 11) / 12; // 10 cards per page
        if (itemPageMax == 0) itemPageMax = 1; // Ensure at least one page
        itemPage.text = $"<{itemPageNow}/{itemPageMax}>";
        for (int i = 0; i < 12; i++)
        {
            if (i < itemDif.Count)
            {
                Database dtb = database.GetComponent<Database>();
                itemImage[i].texture = dtb.itemsImage[itemDif[i].x];
                string fullName = idtb.ItemNamess[itemDif[i].x];
                // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                int spaceIndex = fullName.IndexOf(' ');
                string codePart = fullName.Substring(0, spaceIndex);
                string namePart = fullName.Substring(spaceIndex + 1);
                itemName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
                itemRemain[i].text = ToShortStringWithSuffix(itemDif[i].y);
            }
            else
            {
                // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                itemImage[i].texture = bgItem;
                // Đổi tên thành "00. None of Card"
                itemName[i].text = "00. <color=#DAC8B3>None of Card";
                itemRemain[i].text = "None"; // Đổi tên thành "Remain: None"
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
                    itemDif.Add(new Vector2Int(i, idtb.itemPrice[i]));
                }
            }
            itemPageNow = 1; // Bắt đầu từ trang 1
            itemPageMax = (itemDif.Count + 11) / 12; // 10 cards per page
            if (itemPageMax == 0) itemPageMax = 1; // Ensure at least one page
            itemPage.text = $"<{itemPageNow}/{itemPageMax}>";
            for (int i = 0; i < 12; i++)
            {
                if (i < itemDif.Count)
                {
                    Database dtb = database.GetComponent<Database>();
                    itemImage[i].texture = dtb.itemsImage[itemDif[i].x];
                    string fullName = idtb.ItemNamess[itemDif[i].x];
                    // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                    int spaceIndex = fullName.IndexOf(' ');
                    string codePart = fullName.Substring(0, spaceIndex);
                    string namePart = fullName.Substring(spaceIndex + 1);
                    itemName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
                    itemRemain[i].text = ToShortStringWithSuffix(itemDif[i].y);
                }
                else
                {
                    // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                    itemImage[i].texture = bgItem;
                    // Đổi tên thành "00. None of Card"
                    itemName[i].text = "00. <color=#DAC8B3>None of Card";
                    itemRemain[i].text = "None"; // Đổi tên thành "Remain: None"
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
                    itemDif.Add(new Vector2Int(i, idtb.itemPrice[i]));
                }
            }
            itemPageNow = 1; // Bắt đầu từ trang 1
            itemPageMax = (itemDif.Count + 11) / 12; // 10 cards per page
            if (itemPageMax == 0) itemPageMax = 1; // Ensure at least one page
            itemPage.text = $"<{itemPageNow}/{itemPageMax}>";
            for (int i = 0; i < 12; i++)
            {
                if (i < itemDif.Count)
                {
                    Database dtb = database.GetComponent<Database>();
                    itemImage[i].texture = dtb.itemsImage[itemDif[i].x];
                    string fullName = idtb.ItemNamess[itemDif[i].x];
                    // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                    int spaceIndex = fullName.IndexOf(' ');
                    string codePart = fullName.Substring(0, spaceIndex);
                    string namePart = fullName.Substring(spaceIndex + 1);
                    itemName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
                    itemRemain[i].text = ToShortStringWithSuffix(itemDif[i].y);
                }
                else
                {
                    // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                    itemImage[i].texture = bgItem;
                    // Đổi tên thành "00. None of Card"
                    itemName[i].text = "00. <color=#DAC8B3>None of Card";
                    itemRemain[i].text = "None"; // Đổi tên thành "Remain: None"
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
            monsterPageNow--;
            for (int i = 0; i < 12; i++)
            {
                int firstIndex = (monsterPageNow - 1) * 12 + i;
                if (firstIndex < monsterDif.Count)
                {
                    Database dtb = database.GetComponent<Database>();
                    monsterImage[i].texture = dtb.cardsImage[monsterDif[firstIndex].x];

                    // Đặt lại mà thành white
                    monsterImage[i].color = new Color(1, 1, 1, 1f);
                    string fullName = cdtb.cardNamesSimplified[monsterDif[firstIndex].x];
                    // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                    int spaceIndex = fullName.IndexOf(' ');
                    string codePart = fullName.Substring(0, spaceIndex);
                    string namePart = fullName.Substring(spaceIndex + 1);
                    monsterName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
                    monsterRemain[i].text = ToShortStringWithSuffix(monsterDif[firstIndex].y);
                }
                else
                {
                    // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                    monsterImage[i].color = new Color(1, 1, 1, 0f);
                    // Đổi tên thành "00. None of Card"
                    monsterName[i].text = "00. <color=#DAC8B3>None of Card";
                    monsterRemain[i].text = "None";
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
            for (int i = 0; i < 12; i++)
            {
                int firstIndex = (monsterPageNow - 1) * 12 + i;
                if (firstIndex < monsterDif.Count)
                {
                    Database dtb = database.GetComponent<Database>();
                    monsterImage[i].texture = dtb.cardsImage[monsterDif[firstIndex].x];
                    // Đặt lại mà thành white
                    monsterImage[i].color = new Color(1, 1, 1, 1f);
                    string fullName = cdtb.cardNamesSimplified[monsterDif[firstIndex].x];

                    // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                    int spaceIndex = fullName.IndexOf(' ');
                    string codePart = fullName.Substring(0, spaceIndex);
                    string namePart = fullName.Substring(spaceIndex + 1);
                    monsterName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
                    monsterRemain[i].text = ToShortStringWithSuffix(monsterDif[firstIndex].y);
                }
                else
                {
                    // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                    monsterImage[i].color = new Color(1, 1, 1, 0f);
                    // Đổi tên thành "00. None of Card"
                    monsterName[i].text = "00. <color=#DAC8B3>None of Card";
                    monsterRemain[i].text = "None";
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
            for (int i = 0; i < 12; i++)
            {
                int firstIndex = (spellPageNow - 1) * 12 + i;
                if (firstIndex < spellDif.Count)
                {
                    Database dtb = database.GetComponent<Database>();
                    spellImage[i].texture = dtb.cardsImage[spellDif[firstIndex].x];
                    // Đặt lại mà thành white
                    spellImage[i].color = new Color(1, 1, 1, 1f);
                    string fullName = cdtb.cardNamesSimplified[spellDif[firstIndex].x];
                    // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                    int spaceIndex = fullName.IndexOf(' ');
                    string codePart = fullName.Substring(0, spaceIndex);
                    string namePart = fullName.Substring(spaceIndex + 1);
                    spellName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
                    spellRemain[i].text = ToShortStringWithSuffix(spellDif[firstIndex].y);
                }
                else
                {
                    // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                    spellImage[i].color = new Color(1, 1, 1, 0f);
                    // Đổi tên thành "00. None of Card"
                    spellName[i].text = "00. <color=#DAC8B3>None of Card";
                    spellRemain[i].text = "None";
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
            for (int i = 0; i < 12; i++)
            {
                int firstIndex = (spellPageNow - 1) * 12 + i;
                if (firstIndex < spellDif.Count)
                {
                    Database dtb = database.GetComponent<Database>();
                    spellImage[i].texture = dtb.cardsImage[spellDif[firstIndex].x];
                    // Đặt lại mà thành white
                    spellImage[i].color = new Color(1, 1, 1, 1f);
                    string fullName = cdtb.cardNamesSimplified[spellDif[firstIndex].x];
                    // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                    int spaceIndex = fullName.IndexOf(' ');
                    string codePart = fullName.Substring(0, spaceIndex);
                    string namePart = fullName.Substring(spaceIndex + 1);
                    spellName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
                    spellRemain[i].text = ToShortStringWithSuffix(spellDif[firstIndex].y);
                }
                else
                {
                    // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                    spellImage[i].color = new Color(1, 1, 1, 0f);
                    // Đổi tên thành "00. None of Card"
                    spellName[i].text = "00. <color=#DAC8B3>None of Card";
                    spellRemain[i].text = "None";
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
            for (int i = 0; i < 12; i++)
            {
                int firstIndex = (itemPageNow - 1) * 12 + i;
                if (firstIndex < itemDif.Count)
                {
                    Database dtb = database.GetComponent<Database>();
                    itemImage[i].texture = dtb.itemsImage[itemDif[firstIndex].x];
                    string fullName = idtb.ItemNamess[itemDif[firstIndex].x];
                    // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                    int spaceIndex = fullName.IndexOf(' ');
                    string codePart = fullName.Substring(0, spaceIndex);
                    string namePart = fullName.Substring(spaceIndex + 1);
                    itemName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
                    itemRemain[i].text = ToShortStringWithSuffix(itemDif[firstIndex].y);
                }
                else
                {
                    // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                    itemImage[i].texture = bgItem;
                    // Đổi tên thành "00. None of Card"
                    itemName[i].text = "00. <color=#DAC8B3>None of Card";
                    itemRemain[i].text = "None"; // Đổi tên thành "Remain: None"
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
            for (int i = 0; i < 12; i++)
            {
                int firstIndex = (itemPageNow - 1) * 12 + i;
                if (firstIndex < itemDif.Count)
                {
                    Database dtb = database.GetComponent<Database>();
                    itemImage[i].texture = dtb.itemsImage[itemDif[firstIndex].x];
                    string fullName = idtb.ItemNamess[itemDif[firstIndex].x];
                    // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                    int spaceIndex = fullName.IndexOf(' ');
                    string codePart = fullName.Substring(0, spaceIndex);
                    string namePart = fullName.Substring(spaceIndex + 1);
                    itemName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
                    itemRemain[i].text = ToShortStringWithSuffix(itemDif[firstIndex].y);
                }
                else
                {
                    // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                    itemImage[i].texture = bgItem;
                    // Đổi tên thành "00. None of Card"
                    itemName[i].text = "00. <color=#DAC8B3>None of Card";
                    itemRemain[i].text = "None"; // Đổi tên thành "Remain: None"
                }
            }
            itemPage.text = $"<{itemPageNow}/{itemPageMax}>";
        }
    }

    void DisplayImageOfThatDeck()
    {   
        purpleBuy = 0;
        blueBuy = 0;
        goldBuy = 0;
        int monster = 0, spell = 0;
        numberOfCardsInDeck = 0;
        for (int i = 1; i < 100; i++)
        {
            if (buyingCards[i] == 0)
            {
                break;
            }
            if (buyingCards[i] <= 20) // Monster cards
            {
                monster++;
                purpleBuy += cdtb.cardPrice[buyingCards[i]];
            }
            else
            {
                spell++;
                blueBuy += cdtb.cardPrice[buyingCards[i]];
            }
            numberOfCardsInDeck++;
        }
        pageMaxforCards = (numberOfCardsInDeck + 9) / 10; // 10 cards per page
        pageNowforCards = 1; // Start from page 1
        if (pageMaxforCards == 0) pageMaxforCards = 1; // Ensure at least one page

        // Gán hình ảnh cho các lá bài  
        for (int i = 0; i < 10; i++)
        {
            RawImage rawImg = ImageCards[i].GetComponent<RawImage>();
            if (i < numberOfCardsInDeck)
            {
                Database dtb = database.GetComponent<Database>();
                rawImg.texture = dtb.cardsImage[buyingCards[i + 1]];
                rawImg.color = new Color(1, 1, 1, 1f); // Đặt lại màu về bình thường
            }
            else
            {
                // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                rawImg.color = new Color(1, 1, 1, 0f);
            }
        }

        numberOfItemsInDeck = 0;
        for (int i = 1; i < 100; i++)
        {
            if (buyingItems[i] == 0)
            {
                break;
            }
            goldBuy += idtb.itemPrice[buyingItems[i]];
            numberOfItemsInDeck++;
        }
        pageNowforItems = 1; // Start from page 1
        pageMaxforItems = (numberOfItemsInDeck + 4) / 5; // 5 items per page
        if (pageMaxforItems == 0) pageMaxforItems = 1; // Ensure at least one page

        // Gán hình ảnh cho các item
        for (int i = 0; i < 5; i++)
        {
            RawImage rawImg = ImageItems[i].GetComponent<RawImage>();
            if (i < numberOfItemsInDeck)
            {
                Database dtb = database.GetComponent<Database>();
                rawImg.texture = dtb.itemsImage[buyingItems[i + 1]];
            }
            else
            {
                // Nếu không có đủ item, làm màu của ô đó thành transparent
                rawImg.texture = bgItem;
            }
        }

        // Cập nhật số lượng quái, phép thuật và item
        UpdateMonsterCount(monster, deckMonsterText1);
        UpdateMonsterCount(spell, deckSpellText1);
        UpdateMonsterCount(numberOfItemsInDeck, deckItemText1);
        UpdateCounts(monster, spell, numberOfItemsInDeck, deckValorText1);

        goldTextBuy.text = ToShortStringWithSuffix(goldBuy);
        purpleTextBuy.text = ToShortStringWithSuffix(purpleBuy);
        blueTextBuy.text = ToShortStringWithSuffix(blueBuy);

        goldTextBuy1.text = ToShortStringWithSuffix(goldBuy);
        purpleTextBuy1.text = ToShortStringWithSuffix(purpleBuy);
        blueTextBuy1.text = ToShortStringWithSuffix(blueBuy);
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
        if (pageNowforCards == 1)
        {
            return;
        }
        else
        {
            pageNowforCards--;
            for (int i = 0; i < 10; i++)
            {
                int firstIndex = (pageNowforCards - 1) * 10 + i + 1;
                RawImage rawImg = ImageCards[i].GetComponent<RawImage>();
                if (firstIndex - 1 < numberOfCardsInDeck)
                {
                    Database dtb = database.GetComponent<Database>();
                    rawImg.texture = dtb.cardsImage[buyingCards[firstIndex]];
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
        if (pageNowforCards == pageMaxforCards)
        {
            return;
        }
        else
        {
            pageNowforCards++;
            for (int i = 0; i < 10; i++)
            {
                int firstIndex = (pageNowforCards - 1) * 10 + i + 1;
                RawImage rawImg = ImageCards[i].GetComponent<RawImage>();
                if (firstIndex - 1 < numberOfCardsInDeck)
                {
                    Database dtb = database.GetComponent<Database>();
                    rawImg.texture = dtb.cardsImage[buyingCards[firstIndex]];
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

    public void turnLeftforItem()
    {
        if (pageNowforItems == 1)
        {
            return;
        }
        else
        {
            pageNowforItems--;
            for (int i = 0; i < 5; i++)
            {
                int firstIndex = (pageNowforItems - 1) * 5 + i + 1;
                RawImage rawImg = ImageItems[i].GetComponent<RawImage>();
                if (firstIndex - 1 < numberOfItemsInDeck)
                {
                    Database dtb = database.GetComponent<Database>();
                    rawImg.texture = dtb.itemsImage[buyingItems[firstIndex]];
                }
                else
                {
                    // Nếu không có đủ item, làm màu của ô đó thành transparent
                    rawImg.texture = bgItem;
                }
            }
        }
    }

    public void turnRightforItem()
    {
        if (pageNowforItems == pageMaxforItems)
        {
            return;
        }
        else
        {
            pageNowforItems++;
            for (int i = 0; i < 5; i++)
            {
                int firstIndex = (pageNowforItems - 1) * 5 + i + 1;
                RawImage rawImg = ImageItems[i].GetComponent<RawImage>();
                if (firstIndex - 1 < numberOfItemsInDeck)
                {
                    Database dtb = database.GetComponent<Database>();
                    rawImg.texture = dtb.itemsImage[buyingItems[firstIndex]];
                }
                else
                {
                    // Nếu không có đủ item, làm màu của ô đó thành transparent
                    rawImg.texture = bgItem;
                }
            }
        }
    }

    public void reserDeck()
    {
        for (int i = 1; i < 100; i++)
        {
            buyingCards[i] = 0; // Đặt tất cả các lá bài về 0
            buyingItems[i] = 0; // Đặt tất cả các item về 0
        }
        numberOfCardsInDeck = 0;
        numberOfItemsInDeck = 0;
        pageMaxforCards = 1;
        pageNowforCards = 1;
        pageMaxforItems = 1;
        pageNowforItems = 1;
        DisplayImageOfThatDeck();
        loadMonsterDifInctdv();
        loadSpellDifInctdv();
    }


    public void inserMonstertCardToDeck(int location)
    {
        int firstIndex = (monsterPageNow - 1) * 10 + location;
        if (firstIndex == 97)
        {
            return;
        }
        if (monsterDif[firstIndex].x > 20)
        {
            if (cdtb.cardCollection[monsterDif[firstIndex].x] == 1)
            {
                notificationManage.changeMessage("You cannot purchase this card because each \"Evolved\" monster card can only be owned once.");
                return;
            }
        }
        if (purpleBuy + cdtb.cardPrice[monsterDif[firstIndex].x] > purple)
        {
            notificationManage.changeMessage("You don’t have enough resources to add this monster card to your inventory.");
            return;
        }

        buyingCards[numberOfCardsInDeck + 1] = monsterDif[firstIndex].x;
        // In ra mọi giá trị của buyingCards để kiểm tra
        SortDeckRow(1, 99);
        DisplayImageOfThatDeck();
        turnRight();
        turnRight();
        turnRight();
        turnRight();
        turnRight();
        turnRight();
        turnRight();
        turnRight();
        turnRight();
    }

    public void inserSpellCardToDeck(int location)
    {
        int firstIndex = (spellPageNow - 1) * 10 + location;
        if (firstIndex == 97)
        {
            return;
        }
        if (blueBuy + cdtb.cardPrice[spellDif[firstIndex].x] > blue)
        {
            notificationManage.changeMessage("You don’t have enough resources to add this spell card to your inventory.");
            return;
        }

        buyingCards[numberOfCardsInDeck + 1] = spellDif[firstIndex].x;
        SortDeckRow(1, 99);
        DisplayImageOfThatDeck();
        turnRight();
        turnRight();
        turnRight();
        turnRight();
        turnRight();
        turnRight();
        turnRight();
        turnRight();
        turnRight();
    }

    public void inserItemToDeck(int location)
    {   
        int firstIndex = (itemPageNow - 1) * 10 + location;
        if (firstIndex == 97)
        {
            return;
        }

        if (goldBuy + idtb.itemPrice[itemDif[firstIndex].x] > gold)
        {
            notificationManage.changeMessage("You don’t have enough resources to add this item to your inventory.");
            return;
        }

        buyingItems[numberOfItemsInDeck + 1] = itemDif[firstIndex].x;
        SortDeckRow2(1, 99);
        DisplayImageOfThatDeck();
        turnRightforItem();
        turnRightforItem();
        turnRightforItem();
        turnRightforItem();
        turnRightforItem();
        turnRightforItem();
        turnRightforItem();
        turnRightforItem();
    }

    public void delCardinDeck(int firstCard)
    {

        int num = buyingCards[firstCard + 1];
        buyingCards[firstCard + 1] = 0;
        SortDeckRow(1, 99); // Sắp xếp lại các lá bài từ cột 1 đến 30
        int turnRightCard = pageNowforCards - 1;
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
        int firstIndex = (pageNowforItems - 1) * 5 + location;
        int turnRightCount = itemPageNow - 1; // Số lần cần lật sang phải
        buyingItems[firstIndex + 1] = 0; // Xóa item khỏi vị trí
        SortDeckRow2(1, 99); // Sắp xếp lại các item từ cột 31 đến 35
        int turnRightforTheItem = pageNowforItems - 1;
        DisplayImageOfThatDeck();
        prepareItemMini();
        for (int i = 0; i < turnRightCount; i++)
        {
            turnRightItem();
        }
        for (int i = 0; i < turnRightforTheItem; i++)
        {
            turnRightforItem();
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

    void SortDeckRow(int j1, int j2)
    {
        List<int> positives = new List<int>();
        int zeroCount = 0;

        // Bước 1: Duyệt qua các phần tử từ cột j1 đến j2 trên dòng currentDeck
        for (int j = j1; j <= j2; j++)
        {
            int value = buyingCards[j];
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
            buyingCards[index++] = val;
        }
        for (int k = 0; k < zeroCount; k++)
        {
            buyingCards[index++] = 0;
        }
    }

    void SortDeckRow2(int j1, int j2)
    {
        List<int> positives = new List<int>();
        int zeroCount = 0;

        // Bước 1: Lấy các phần tử trong đoạn [j1, j2]
        for (int j = j1; j <= j2; j++)
        {
            int value = buyingItems[j];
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
            buyingItems[index++] = val;
        }
        for (int k = 0; k < zeroCount; k++)
        {
            buyingItems[index++] = 0;
        }
    }

    public void MoveTheMiniConfirmPurschace()
    {
        // Đưa vị trí của miniConfirmPurchase về vị trí local là x = 2776, y = 1570.2
        shopConfirmManage.transform.localPosition = new Vector3(2776, 1570.2f, 0);
    }

    public void CancelWhenBuying()
    {
        // Đưa vị trí của miniConfirmPurchase về vị trí local là x = -5600, y = 6117
        shopConfirmManage.transform.localPosition = new Vector3(-5600, 4568, 0);

        // Đưa vị trí của miniConfirmPurchase_Random về vị trí local là x = -5600, y = 3180
        shopConfirmManage_Random.transform.localPosition = new Vector3(-5600, 3180, 0);
    }

    public void BuyingDone()
    {
        // Thêm mọi lá ở buyingCards vào cdtb.cardCollection
        for (int i = 1; i < 100; i++)
        {
            if (buyingCards[i] == 0)
            {
                break;
            }
            if (buyingCards[i] <= 67) // Monster cards
            {
                cdtb.cardCollection[buyingCards[i]]++;
                purple -= cdtb.cardPrice[buyingCards[i]]; // Trừ đi số lượng purple
            }
            else // Spell cards
            {
                cdtb.cardCollection[buyingCards[i]]++;
                blue -= cdtb.cardPrice[buyingCards[i]]; // Trừ đi số lượng blue
            }
        }

        // Thêm mọi item ở buyingItems vào idtb.itemCollection
        for (int i = 1; i < 100; i++)
        {
            if (buyingItems[i] == 0)
            {
                break;
            }
            gold -= idtb.itemPrice[buyingItems[i]]; // Trừ đi số lượng gold
            idtb.itemCollection[buyingItems[i]]++;
        }

        PlayerPrefs.SetInt("gold", gold);
        PlayerPrefs.SetInt("purple", purple);
        PlayerPrefs.SetInt("blue", blue);

        // Cập nhập lại tài nguyên
        goldText.text = ToShortStringWithSuffix(gold);
        purpleText.text = ToShortStringWithSuffix(purple);
        blueText.text = ToShortStringWithSuffix(blue);
        

        // Cập nhập lại cho các vị trí khác
        reserDeck();
        ddtb.ResetDropdown();
        ddtb.prepareMonster();
        ddtb.loadMonsterDifInctdv();

        ddtb.ResetDropdown2();
        ddtb.prepareSpell();
        ddtb.loadSpellDifInctdv();

        ddtb.manageItem(0);
        ddtb.manageTheItem();

        pt2.loadImage();

        cdtb.SaveCardCollection();
        idtb.SaveItemCollection();
    }

    public void randomBuy(string question)
    {
        // Đưa vị trí của miniConfirmPurchase về vị trí local là x = 2776, y = 1570.2
        shopConfirmManage_Random.transform.localPosition = new Vector3(2776, 1570.2f, 0);

        // Hiển thị câu hỏi
        questions.text = question;
    }

    public void BuyingRandom()
    {
        CancelWhenBuying();
        if (questions.text == "Purchase a random monster card for 120 Purple Crystal?")
        {
            // Kiểm tra xem có đủ purple để mua không
            if (purple < 120)
            {
                notificationManage.changeMessage("You don’t have enough Purple Crystal to purchase a random monster card.");
                return;
            }

            // Random mua một lá bài quái vật có id từ 1 đến 67 và nếu lá bài đó từ 21 đến 67 và đã có trong bộ bài thì sẽ random mua lại
            int randomMonsterId;
            do
            {
                randomMonsterId = Random.Range(1, 68); // 68 is exclusive
            } while (cdtb.cardCollection[randomMonsterId] > 0 && randomMonsterId > 20);

            // Thêm lá bài quái vật vào cardCollection
            cdtb.cardCollection[randomMonsterId]++;

            // Trừ đi số lượng purple
            purple -= 120;

            PlayerPrefs.SetInt("purple", purple);

            // Cập nhập lại tài nguyên
            purpleText.text = ToShortStringWithSuffix(purple);

            // Cập nhập lại cho các vị trí khác
            ddtb.ResetDropdown();
            ddtb.prepareMonster();
            ddtb.loadMonsterDifInctdv();

            pt2.loadImage();

            Texture texture = database.GetComponent<Database>().cardsImage[randomMonsterId];
            // Hiển thị thông báo mua thành công
            monsterMiniManagement.remainChange(texture);

            cdtb.SaveCardCollection();
        }
        else if (questions.text == "Purchase a random spell card for 120 Blue Crystal?")
        {
            // Kiểm tra xem có đủ blue để mua không
            if (blue < 120)
            {
                notificationManage.changeMessage("You don’t have enough Blue Crystal to purchase a random spell card.");
                return;
            }

            // Random mua một lá bài phép thuật có id từ 68 đến 107
            int randomSpellId = Random.Range(68, 108); // 108 is exclusive

            // Thêm lá bài phép thuật vào cardCollection
            cdtb.cardCollection[randomSpellId]++;

            // Trừ đi số lượng blue
            blue -= 120;

            PlayerPrefs.SetInt("blue", blue);

            // Cập nhập lại tài nguyên
            blueText.text = ToShortStringWithSuffix(blue);

            // Cập nhập lại cho các vị trí khác
            ddtb.ResetDropdown2();
            ddtb.prepareSpell();
            ddtb.loadSpellDifInctdv();

            pt2.loadImage();

            Texture texture = database.GetComponent<Database>().cardsImage[randomSpellId];
            // Hiển thị thông báo mua thành công
            spellMiniManagement.remainChange(texture);

            cdtb.SaveCardCollection();
        }
        else
        {
            // Kiểm tra xem có đủ gold để mua không
            if (gold < 340)
            {
                notificationManage.changeMessage("You don’t have enough Gold to purchase a random item.");
                return;
            }

            // Random mua một item có id từ 1 đến 20
            int randomItemId = Random.Range(1, 21);

            // Thêm item vào itemCollection
            idtb.itemCollection[randomItemId]++;

            // Trừ đi số lượng gold
            gold -= 340;

            PlayerPrefs.SetInt("gold", gold);

            // Cập nhập lại tài nguyên
            goldText.text = ToShortStringWithSuffix(gold);

            // Cập nhập lại cho các vị trí khác
            ddtb.manageItem(0);
            ddtb.manageTheItem();

            pt2.loadImage();

            Texture texture = database.GetComponent<Database>().itemsImage[randomItemId];
            // Hiển thị thông báo mua thành công
            itemMiniManagement.remainChange(texture);

            idtb.SaveItemCollection();
        }
    }    
}
