using System.Text;
using TMPro;
using UnityEngine;

public class ItemsDatabase : MonoBehaviour
{
    // Mảng chứa số lượng item (index từ 1 → 23)
    public int[] itemCollection = new int[24];
    public string[] ItemNamess = new string[24] {
        "00. NONE",
        "01. IRONVEIL",
        "02. STONEHIDE",
        "03. BLAZEFANG",
        "04. DREADPLATE",
        "05. BULWARK",
        "06. STORMFANG",
        "07. ASHGUARD",
        "08. MOONCARAPACE",
        "09. THORNMAIL",
        "10. SHADOWFANG",
        "11. IRONHOLD",
        "12. SUNWALL",
        "13. FROSTPLATE",
        "14. VOIDEDGE",
        "15. GRAVEMARK",
        "16. DAWNGUARD",
        "17. SOULREAVER",
        "18. AEGISBORN",
        "19. HEXMAIL",
        "20. STARFANG",
        "21. EMBERFORGE",
        "22. NIGHTREND",
        "23. SKYBINDER"
    };

    public int[] itemPrice = new int[24]
    {
        0, 390, 390, 210, 100, 820, 210, 210, 820, 100,
        390, 210, 390, 210, 820, 390, 100, 210, 390, 210,
        390, 2000, 2000, 2000
    };

    public float[] itemMana = new float[24]
    {
        0f, 0.5f, 0.5f, 0.4f, 0.3f, 0.6f, 0.4f, 0.4f, 0.6f, 0.3f,
        0.5f, 0.4f, 0.5f, 0.4f, 0.6f, 0.5f, 0.3f, 0.4f, 0.5f, 0.4f,
        0.5f, 0.9f, 0.7f, 0.5f
    };

    public float[,] itemStats = new float[24, 8]
    {
        {0.5f, 0f, 0f, 0f, 0.1f, 0f, 5f, 0f}, // Item 0
        {0.5f, 0f, 0f, 0f, 0.1f, 0f, 5f, 0f}, // Item 1
        {0f, 0.3f, 0f, 0f, 0f, 0.2f, 0f, 1.3f}, // Item 2
        {0f, 0f, 0.4f, 0f, 0f, 0.1f, 0f, 0f}, // Item 3
        {0f, 0f, 0f, 0.3f, 0f, 0f, 5f, 0f}, // Item 4
        {0.4f, 0f, 0.2f, 0f, 0.1f, 0f, 0f, 0f}, // Item 5
        {0.5f, 0f, 0f, 0f, 0f, 0.1f, 0f, 0f}, // Item 6
        {0f, 0f, 0.4f, 0f, 0f, 0f, 5f, 0f}, // Item 7
        {0.4f, 0.3f, 0f, 0f, 0f, 0f, 0f, 1.3f}, // Item 8
        {0f, 0f, 0f, 0f, 0.1f, 0.2f, 0f, 0f}, // Item 9
        {0.3f, 0f, 0f, 0.3f, 0f, 0f, 5f, 0f}, // Item 10
        {0f, 0.3f, 0f, 0f, 0f, 0.2f, 0f, 0f}, // Item 11
        {0f, 0f, 0.4f, 0f, 0.1f, 0f, 0f, 0f}, // Item 12
        {0f, 0f, 0f, 0.3f, 0f, 0.1f, 0f, 0f}, // Item 13
        {0f, 0.4f, 0f, 0f, 0f, 0f, 0f, 1.3f}, // Item 14
        {0.5f, 0f, 0f, 0f, 0.2f, 0f, 0f, 0f}, // Item 15
        {0f, 0f, 0f, 0.2f, 0.2f, 0f, 0f, 0f}, // Item 16
        {0f, 0f, 0.3f, 0f, 0f, 0.1f, 0f, 0f}, // Item 17
        {0.3f, 0.3f, 0f, 0f, 0f, 0f, 0f, 0f}, // Item 18
        {0f, 0.3f, 0f, 0f, 0f, 0f, 5f, 0f}, // Item 19
        {0f, 0f, 0.4f, 0f, 0f, 0.2f, 0f, 0f}, // Item 20
        {0f, 0.5f, 0.4f, 0f, 0f, 0.5f, 0f, 0f}, // Item 21
        {0f, 0.4f, 0.4f, 0f, 0f, 0.8f, 0f, 0f}, // Item 22
        {0.8f, 0f, 0.4f, 0f, 0.7f, 0f, 0f, 0f}  // Item 23
    };

    public string[] itemDescriptions = new string[24]
    {
        "None",
        "At end of turn, heal your lowest health monster by 0.3",
        "Once per match, gain 1 extra activation without consuming mana",
        "After your monster destroys one, gain 1 'Assault' point",
        "Negate the first enemy spell that targets your monster each match",
        "When equipped, revive the last defeated 'VALORBORN' monster",
        "When taking damage, deal 0.2 back to the attacker",
        "After you play a spell, draw 1 card and discard 1 card",
        "When activated, prevent all damage for 1 monster this turn",
        "Each time you activate an item, heal your player by 0.2",
        "The equipped monster gains 'Shielded' for one turn",
        "When you activate this, the next enemy spell is delayed by 1 turn",
        "Once per turn, sacrifice 1 'Assault' to gain +0.3 power until end of turn",
        "When activated, apply 'Frozen' to the next enemy monster summoned",
        "Skip opponent's draw step next turn",
        "When used, revive a random monster from your wait zone with 0.2 less power",
        "Reduce all damage taken by 0.2 this turn",
        "If your monster battles, deal 0.2 burn damage to enemy player",
        "After activation, draw 1 card if you control a 'VALORBORN' monster",
        "Next monster summoned costs 0.2 less mana",
        "Grants 'Attack' effect to a random friendly monster this turn",
        "This card's effect will be available in the final version.",
        "This card's effect will be available in the final version.",
        "This card's effect will be available in the final version."
    };

    public Texture[] itemIcons = new Texture[8];

    public TextMeshProUGUI InfoCardsProfile1Item;
    public TextMeshProUGUI InfoCardsProfile2Item;
    public TextMeshProUGUI InfoCardsProfile3Item;
    public TextMeshProUGUI InfoCardsProfile4Item;
    public TextMeshProUGUI InfoCardsProfile5Item;
    public TextMeshProUGUI InfoCardsProfile6Item;

    void Start()
    {
        LoadItemCollection();
        LoadItemInfoToProfile();
    }

    private void LoadItemCollection()
    {
        string data = PlayerPrefs.GetString("myItems", "");
        string[] entries = data.Split('|');

        foreach (string entry in entries)
        {
            string[] pair = entry.Split(':');
            if (pair.Length != 2) continue;

            int itemId = int.Parse(pair[0]);
            int amount = int.Parse(pair[1]);

            if (itemId >= 1 && itemId <= 23)
            {
                itemCollection[itemId] = amount;
            }
        }
    }

    private void LoadItemInfoToProfile()
    {
        int item = 0;
        for (int i = 1; i <= 23; i++)
        {
            if (itemCollection[i] > 0)
            {
                item++;
            }
        }

        string[] parts1 = InfoCardsProfile1Item.text.Split('/');
        if (parts1.Length == 2)
        {
            InfoCardsProfile1Item.text = $"{item}/{parts1[1]}";
        }

        string[] parts2 = InfoCardsProfile2Item.text.Split('/');
        if (parts2.Length == 2)
        {
            InfoCardsProfile2Item.text = $"{item}/{parts2[1]}";
        }
    }

    public string ConvertItemCollectionToString()
    {
        StringBuilder sb = new StringBuilder();

        for (int i = 1; i < itemCollection.Length; i++)
        {
            if (i > 1)
                sb.Append("|"); // thêm '|' nếu không phải phần tử đầu tiên

            sb.Append(i + ":" + itemCollection[i]);
        }

        return sb.ToString();
    }

    public void SaveItemCollection()
    {
        string itemData = ConvertItemCollectionToString();
        PlayerPrefs.SetString("myItems", itemData);
        PlayerPrefs.Save();
    }
}
