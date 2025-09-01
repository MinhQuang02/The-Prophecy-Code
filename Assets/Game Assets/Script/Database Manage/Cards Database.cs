using UnityEngine;
using TMPro;
using System.Text;

public class CardsDatabase : MonoBehaviour
{
    // Mảng 107 lá bài, dùng index từ 1 đến 107 (bỏ qua index 0)
    public int[] cardCollection = new int[108];
    public string[] cardNamesSimplified = new string[108] {
        "None",
        "01. AZRAKAR",
        "02. MALVETH",
        "03. DRAVOKH",
        "04. XELRATH",
        "05. UMBRAXIS",
        "06. VELMORA",
        "07. THORNEUS",
        "08. NYZZOR",
        "09. KHALRETH",
        "10. MORDHANE",
        "11. ZARVOK",
        "12. ESHKARIEL",
        "13. DAEMORA",
        "14. NIHRAZEL",
        "15. VARNOKH",
        "16. ASHVAIL",
        "17. NOCTHERON",
        "18. KELZATH",
        "19. MORVYNN",
        "20. RHAZUL",

        "01.A AZRAKAR",
        "01.B AZRAKAR",

        "02.A MALVETH",
        "02.B MALVETH",
        "02.C MALVETH",
        "02.D MALVETH",

        "03.A DRAVOKH",
        "03.B DRAVOKH",

        "04.A XELRATH",
        "04.B XELRATH",

        "05.A UMBRAXIS",
        "05.B UMBRAXIS",

        "06.A VELMORA",
        "06.B VELMORA",

        "07.A THORNEUS",
        "07.B THORNEUS",

        "08.A NYZZOR",
        "08.B NYZZOR",

        "09.A KHALRETH",
        "09.B KHALRETH",
        "09.C KHALRETH",
        "09.D KHALRETH",

        "10.A MORDHANE",

        "11.A ZARVOK",
        "11.B ZARVOK",

        "12.A ESHKARIEL",

        "13.A DAEMORA",
        "13.B DAEMORA",
        "13.C DAEMORA",
        "13.D DAEMORA",

        "14.A NIHRAZEL",
        "14.B NIHRAZEL",
        "14.C NIHRAZEL",

        "15.A VARNOKH",
        "15.B VARNOKH",
        "15.C VARNOKH",

        "16.A ASHVAIL",
        "16.B ASHVAIL",

        "17.A NOCTHERON",
        "17.B NOCTHERON",

        "18.A KELZATH",
        "18.B KELZATH",
        "18.C KELZATH",

        "19.A MORVYNN",
        "19.B MORVYNN",

        "20.A RHAZUL",
        "20.B RHAZUL",

        "01. VALOR CALL",
        "02. FROST GIFT",
        "03. BLOOD PACT",
        "04. MANA PACT",
        "05. HAND SHOW",
        "06. CURSED RISE",
        "07. VALOR RISE",
        "08. ASCEND CALL",
        "09. VALOR UP",
        "10. CHARGE LOCK",
        "11. PEACE TURN",
        "12. MANA RITUAL",
        "13. THORN GUARD",
        "14. GRAVE CUT",
        "15. CARD SEEKER",
        "16. MIGHT BET",
        "17. ARCANE GIFT",
        "18. BLOOD RITUAL",
        "19. EVO CALL",
        "20. FORM CLEAN",

        "01. WEAK WAVE",
        "02. RUSH STEP",
        "03. PRESS MIGHT",
        "04. IRON GUARD",
        "05. DUAL HIT",
        "06. REVENGE BUFF",
        "07. BATTLE DRAW",
        "08. ASSAULT GIFT",
        "09. FATE PULL",
        "10. TURN SEAL",
        "11. FOE HEAL",
        "12. FROZEN CALL",
        "13. BLOOD KILL",
        "14. KILL GROW",
        "15. MIGHT BOOST",
        "16. RAGE STRIKE",
        "17. FURY HIT",
        "18. HAND POWER",
        "19. CURSE HIT",
        "20. GLIMPSE FIVE"
    };

    public int[] cardPrice = new int[108];


    public int[] temo = new int[108] {
        0, 100, 180, 100, 100, 100, 100, 100, 100, 180,
        70, 100, 70, 180, 130, 130, 100, 100, 130, 100,
        100, 130, 110, 150, 160, 130, 110, 150, 110, 160,
        130, 150, 80, 130, 110, 160, 150, 130, 110, 150,
        160, 130, 80, 150, 130, 110, 150, 110, 160, 150,
        150, 130, 110, 160, 150, 130, 160, 110, 130, 150,
        160, 130, 150, 110, 130, 150, 160, 130, 150, 180,
        120, 120, 120, 90, 150, 210, 90, 120, 120, 90,
        180, 150, 180, 150, 120, 90, 180, 90, 150, 150,
        120, 90, 90, 150, 250, 150, 90, 90, 90, 120,
        120, 120, 180, 150, 150, 180, 90, 90
    };

    public TextMeshProUGUI InfoCardsProfile1Monster;
    public TextMeshProUGUI InfoCardsProfile2Monster;
    public TextMeshProUGUI InfoCardsProfile3Monster;
    public TextMeshProUGUI InfoCardsProfile4Monster;
    public TextMeshProUGUI InfoCardsProfile5Monster;
    public TextMeshProUGUI InfoCardsProfile6Monster;

    public TextMeshProUGUI InfoCardsProfile1Spell;
    public TextMeshProUGUI InfoCardsProfile2Spell;
    public TextMeshProUGUI InfoCardsProfile3Spell;
    public TextMeshProUGUI InfoCardsProfile4Spell;
    public TextMeshProUGUI InfoCardsProfile5Spell;
    public TextMeshProUGUI InfoCardsProfile6Spell;

    void Awake()
    {
        LoadCardCollection();
        LoadCardInfoToProfile();
    }

    // Cập nhật mảng từ PlayerPrefs
    private void LoadCardCollection()
    {
        string data = PlayerPrefs.GetString("MyCards", "");
        string[] entries = data.Split('|');

        foreach (string entry in entries)
        {
            string[] pair = entry.Split(':');
            if (pair.Length != 2) continue;

            int cardId = int.Parse(pair[0]);
            int amount = int.Parse(pair[1]);

            // Bảo vệ index nằm trong phạm vi
            if (cardId >= 1 && cardId <= 107)
            {
                cardCollection[cardId] = amount;
            }
        }
    }

    // Đọc thông tin của các lá bài hiện có vào phần thống kê Profile
    private void LoadCardInfoToProfile()
    {
        int monsterCard = 0, spellCard = 0;
        for (int i = 1; i <= 107; i++)
        {
            if (cardCollection[i] > 0)
            {
                if (i <= 67)
                    monsterCard++;
                else
                    spellCard++;
            }
        }
        string[] parts1 = InfoCardsProfile1Monster.text.Split('/');
        if (parts1.Length == 2)
        {
            InfoCardsProfile1Monster.text = $"{monsterCard}/{parts1[1]}";
        }

        string[] parts2 = InfoCardsProfile2Monster.text.Split('/');
        if (parts2.Length == 2)
        {
            InfoCardsProfile2Monster.text = $"{monsterCard}/{parts2[1]}";
        }

        string[] parts3 = InfoCardsProfile1Spell.text.Split('/');
        if (parts3.Length == 2)
        {
            InfoCardsProfile1Spell.text = $"{spellCard}/{parts3[1]}";
        }

        string[] parts4 = InfoCardsProfile2Spell.text.Split('/');
        if (parts4.Length == 2)
        {
            InfoCardsProfile2Spell.text = $"{spellCard}/{parts4[1]}";
        }
    }

    public string ConvertCardCollectionToString()
    {
        StringBuilder sb = new StringBuilder();

        for (int i = 1; i < cardCollection.Length; i++)
        {
            if (i > 1)
                sb.Append("|"); // thêm '|' nếu không phải phần tử đầu tiên

            sb.Append(i + ":" + cardCollection[i]);
        }

        return sb.ToString();
    }

    public void SaveCardCollection()
    {
        string cardData = ConvertCardCollectionToString();
        PlayerPrefs.SetString("MyCards", cardData);
        PlayerPrefs.Save();
    }
}
