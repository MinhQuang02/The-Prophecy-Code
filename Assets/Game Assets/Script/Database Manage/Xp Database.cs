using System.Drawing;
using TMPro;
using UnityEngine;

public class XpDatabase : MonoBehaviour
{
    // Chỉ số ở mức level hiện tại
    float hp;
    float mana;
    float regenHp;
    float regenMana;
    float atk;
    float def;
    int respawnTime;
    float mana2;
    int xpToLevelUp;
    int currentLevel;
    int currentXp;

    // Text hiển thị từng chỉ số riêng
    public TextMeshProUGUI hpText;
    public TextMeshProUGUI manaText;
    public TextMeshProUGUI regenHpText;
    public TextMeshProUGUI regenManaText;
    public TextMeshProUGUI atkText;
    public TextMeshProUGUI defText;
    public TextMeshProUGUI respawnText;
    public TextMeshProUGUI mana2Text;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI xpText;

    // Text hiển thị từng chỉ số ở deck
    public TextMeshProUGUI hpDeckText;
    public TextMeshProUGUI manaDeckText;
    public TextMeshProUGUI regenHpDeckText;
    public TextMeshProUGUI regenManaDeckText;
    public TextMeshProUGUI atkDeckText;
    public TextMeshProUGUI defDeckText;
    public TextMeshProUGUI respawnDeckText;
    public TextMeshProUGUI mana2DeckText;

    // Text hiển thị từng chỉ số ở deck1
    public TextMeshProUGUI hpDeckText1;
    public TextMeshProUGUI manaDeckText1;
    public TextMeshProUGUI regenHpDeckText1;
    public TextMeshProUGUI regenManaDeckText1;
    public TextMeshProUGUI atkDeckText1;
    public TextMeshProUGUI defDeckText1;
    public TextMeshProUGUI respawnDeckText1;
    public TextMeshProUGUI mana2DeckText1;

    // Text hiển thị từng chỉ số ở deck2
    public TextMeshProUGUI hpDeckText2;
    public TextMeshProUGUI manaDeckText2;
    public TextMeshProUGUI regenHpDeckText2;
    public TextMeshProUGUI regenManaDeckText2;
    public TextMeshProUGUI atkDeckText2;
    public TextMeshProUGUI defDeckText2;
    public TextMeshProUGUI respawnDeckText2;
    public TextMeshProUGUI mana2DeckText2;

    // Text hiển thị từng chỉ số ở deck3
    public TextMeshProUGUI hpDeckText3;
    public TextMeshProUGUI manaDeckText3;
    public TextMeshProUGUI regenHpDeckText3;
    public TextMeshProUGUI regenManaDeckText3;
    public TextMeshProUGUI atkDeckText3;
    public TextMeshProUGUI defDeckText3;
    public TextMeshProUGUI respawnDeckText3;
    public TextMeshProUGUI mana2DeckText3;

    // Text hiển thị từng chỉ số ở deck4
    public TextMeshProUGUI hpDeckText4;
    public TextMeshProUGUI manaDeckText4;
    public TextMeshProUGUI regenHpDeckText4;
    public TextMeshProUGUI regenManaDeckText4;
    public TextMeshProUGUI atkDeckText4;
    public TextMeshProUGUI defDeckText4;
    public TextMeshProUGUI respawnDeckText4;
    public TextMeshProUGUI mana2DeckText4;

    // Text hiển thị từng chỉ số ở play
    public TextMeshProUGUI hpPlayText;
    public TextMeshProUGUI manaPlayText;
    public TextMeshProUGUI regenHpPlayText;
    public TextMeshProUGUI regenManaPlayText;
    public TextMeshProUGUI atkPlayText;
    public TextMeshProUGUI defPlayText;
    public TextMeshProUGUI respawnPlayText;
    public TextMeshProUGUI mana2PlayText;

    // GameObject hiển thị minh họa về xp
    public GameObject xpImage;


    public void ParseLevelData(string data)
    {
        string[] values = data.Split('|');

        if (values.Length == 9)
        {
            float hp_ = float.Parse(values[0]);
            float mana_ = float.Parse(values[1]);
            float regenHp_ = float.Parse(values[2]);
            float regenMana_ = float.Parse(values[3]);
            float atk_ = float.Parse(values[4]);
            float def_ = float.Parse(values[5]);
            int respawnTime_ = int.Parse(values[6]);
            float mana2_ = float.Parse(values[7]);
            int xp_ = int.Parse(values[8]);
        }
        else if (values.Length == 11)
        {
            hp = float.Parse(values[0]);
            mana = float.Parse(values[1]);
            regenHp = float.Parse(values[2]);
            regenMana = float.Parse(values[3]);
            atk = float.Parse(values[4]);
            def = float.Parse(values[5]);
            respawnTime = int.Parse(values[6]);
            mana2 = float.Parse(values[7]);
            xpToLevelUp = int.Parse(values[8]);
            currentLevel = int.Parse(values[9]);
            currentXp = int.Parse(values[10]);
        }
    }



    void Awake()
    {
        string data = PlayerPrefs.GetString("player_status");
        ParseLevelData(data);

        if (hpText != null) hpText.text = hp.ToString("F1");
        if (manaText != null) manaText.text = mana.ToString("F1");
        if (regenHpText != null) regenHpText.text = regenHp.ToString("F1");
        if (regenManaText != null) regenManaText.text = regenMana.ToString("F1");
        if (atkText != null) atkText.text = atk.ToString("F1");
        if (defText != null) defText.text = def.ToString("F1");
        if (respawnText != null) respawnText.text = "-" + respawnTime.ToString();
        if (mana2Text != null) mana2Text.text = mana2.ToString("F1");
        if (levelText != null) levelText.text = currentLevel.ToString("D2");
        if (xpText != null) xpText.text = $"{currentXp}/{xpToLevelUp}";

        if (hpDeckText != null) hpDeckText.text = hp.ToString("F1") + "<color=#F0DFC5> (+0.0)</color>";
        if (manaDeckText != null) manaDeckText.text = mana.ToString("F1") + "<color=#F0DFC5> (+0.0)</color>";
        if (regenHpDeckText != null) regenHpDeckText.text = regenHp.ToString("F1") + "<color=#F0DFC5> (+0.0)</color>";
        if (regenManaDeckText != null) regenManaDeckText.text = regenMana.ToString("F1") + "<color=#F0DFC5> (+0.0)</color>";
        if (atkDeckText != null) atkDeckText.text = atk.ToString("F1") + "<color=#F0DFC5> (+0.0)</color>";
        if (defDeckText != null) defDeckText.text = def.ToString("F1") + "<color=#F0DFC5> (+0.0)</color>";
        if (respawnDeckText != null) respawnDeckText.text = "-" + respawnTime.ToString() + "<color=#F0DFC5> (-0)</color>";
        if (mana2DeckText != null) mana2DeckText.text = mana2.ToString("F1") + "<color=#F0DFC5> (+0.0)</color>";

        if (hpDeckText1 != null) hpDeckText1.text = hp.ToString("F1") + "<color=#F0DFC5> (+0.0)</color>";
        if (manaDeckText1 != null) manaDeckText1.text = mana.ToString("F1") + "<color=#F0DFC5> (+0.0)</color>";
        if (regenHpDeckText1 != null) regenHpDeckText1.text = regenHp.ToString("F1") + "<color=#F0DFC5> (+0.0)</color>";
        if (regenManaDeckText1 != null) regenManaDeckText1.text = regenMana.ToString("F1") + "<color=#F0DFC5> (+0.0)</color>";
        if (atkDeckText1 != null) atkDeckText1.text = atk.ToString("F1") + "<color=#F0DFC5> (+0.0)</color>";
        if (defDeckText1 != null) defDeckText1.text = def.ToString("F1") + "<color=#F0DFC5> (+0.0)</color>";
        if (respawnDeckText1 != null) respawnDeckText1.text = "-" + respawnTime.ToString() + "<color=#F0DFC5> (-0)</color>";
        if (mana2DeckText1 != null) mana2DeckText1.text = mana2.ToString("F1") + "<color=#F0DFC5> (+0.0)</color>";

        if (hpDeckText2 != null) hpDeckText2.text = hp.ToString("F1") + "<color=#F0DFC5> (+0.0)</color>";
        if (manaDeckText2 != null) manaDeckText2.text = mana.ToString("F1") + "<color=#F0DFC5> (+0.0)</color>";
        if (regenHpDeckText2 != null) regenHpDeckText2.text = regenHp.ToString("F1") + "<color=#F0DFC5> (+0.0)</color>";
        if (regenManaDeckText2 != null) regenManaDeckText2.text = regenMana.ToString("F1") + "<color=#F0DFC5> (+0.0)</color>";
        if (atkDeckText2 != null) atkDeckText2.text = atk.ToString("F1") + "<color=#F0DFC5> (+0.0)</color>";
        if (defDeckText2 != null) defDeckText2.text = def.ToString("F1") + "<color=#F0DFC5> (+0.0)</color>";
        if (respawnDeckText2 != null) respawnDeckText2.text = "-" + respawnTime.ToString() + "<color=#F0DFC5> (-0)</color>";
        if (mana2DeckText2 != null) mana2DeckText2.text = mana2.ToString("F1") + "<color=#F0DFC5> (+0.0)</color>";

        if (hpDeckText3 != null) hpDeckText3.text = hp.ToString("F1") + "<color=#F0DFC5> (+0.0)</color>";
        if (manaDeckText3 != null) manaDeckText3.text = mana.ToString("F1") + "<color=#F0DFC5> (+0.0)</color>";
        if (regenHpDeckText3 != null) regenHpDeckText3.text = regenHp.ToString("F1") + "<color=#F0DFC5> (+0.0)</color>";
        if (regenManaDeckText3 != null) regenManaDeckText3.text = regenMana.ToString("F1") + "<color=#F0DFC5> (+0.0)</color>";
        if (atkDeckText3 != null) atkDeckText3.text = atk.ToString("F1") + "<color=#F0DFC5> (+0.0)</color>";
        if (defDeckText3 != null) defDeckText3.text = def.ToString("F1") + "<color=#F0DFC5> (+0.0)</color>";
        if (respawnDeckText3 != null) respawnDeckText3.text = "-" + respawnTime.ToString() + "<color=#F0DFC5> (-0)</color>";
        if (mana2DeckText3 != null) mana2DeckText3.text = mana2.ToString("F1") + "<color=#F0DFC5> (+0.0)</color>";

        if (hpPlayText != null) hpPlayText.text = hp.ToString("F1") + "<color=#F0DFC5> (+0.0)</color>";
        if (manaPlayText != null) manaPlayText.text = mana.ToString("F1") + "<color=#F0DFC5> (+0.0)</color>";
        if (regenHpPlayText != null) regenHpPlayText.text = regenHp.ToString("F1") + "<color=#F0DFC5> (+0.0)</color>";
        if (regenManaPlayText != null) regenManaPlayText.text = regenMana.ToString("F1") + "<color=#F0DFC5> (+0.0)</color>";
        if (atkPlayText != null) atkPlayText.text = atk.ToString("F1") + "<color=#F0DFC5> (+0.0)</color>";
        if (defPlayText != null) defPlayText.text = def.ToString("F1") + "<color=#F0DFC5> (+0.0)</color>";
        if (respawnPlayText != null) respawnPlayText.text = "-" + respawnTime.ToString() + "<color=#F0DFC5> (-0)</color>";
        if (mana2PlayText != null) mana2PlayText.text = mana2.ToString("F1") + "<color=#F0DFC5> (+0.0)</color>";

        // Chiều dài của xpImage là currentXp / xpToLevelUp * 457
        if (xpImage != null)
        {
            float xpLength = (float)currentXp / xpToLevelUp * 457f;
            RectTransform rectTransform = xpImage.GetComponent<RectTransform>();
            rectTransform.sizeDelta = new Vector2(xpLength, rectTransform.sizeDelta.y);
        }
    }

    public void ProcessItemStats(float[] itemStatsCurrent)
    {
        if (itemStatsCurrent == null || itemStatsCurrent.Length != 8)
        {
            return;
        }

        // Cập nhập lại các text
        if (hpDeckText != null) hpDeckText.text = UpdateBonusText(itemStatsCurrent[0], itemStatsCurrent[0].ToString("0.0"), hpDeckText);
        if (manaDeckText != null) manaDeckText.text = UpdateBonusText(itemStatsCurrent[1], itemStatsCurrent[1].ToString("0.0"), manaDeckText);
        if (atkDeckText != null) atkDeckText.text = UpdateBonusText(itemStatsCurrent[2], itemStatsCurrent[2].ToString("0.0"), atkDeckText);
        if (defDeckText != null) defDeckText.text = UpdateBonusText(itemStatsCurrent[3], itemStatsCurrent[3].ToString("0.0"), defDeckText);
        if (regenHpDeckText != null) regenHpDeckText.text = UpdateBonusText(itemStatsCurrent[4], itemStatsCurrent[4].ToString("0.0"), regenHpDeckText);
        if (regenManaDeckText != null) regenManaDeckText.text = UpdateBonusText(itemStatsCurrent[5], itemStatsCurrent[5].ToString("0.0"), regenManaDeckText);
        if (respawnDeckText != null) respawnDeckText.text = UpdateBonusTextforRespawnTime(itemStatsCurrent[6], itemStatsCurrent[6].ToString("0"), respawnDeckText);
        if (mana2DeckText != null) mana2DeckText.text = UpdateBonusText(itemStatsCurrent[7], itemStatsCurrent[7].ToString("0.0"), mana2DeckText);

        if (hpDeckText1 != null) hpDeckText1.text = UpdateBonusText(itemStatsCurrent[0], itemStatsCurrent[0].ToString("0.0"), hpDeckText1);
        if (manaDeckText1 != null) manaDeckText1.text = UpdateBonusText(itemStatsCurrent[1], itemStatsCurrent[1].ToString("0.0"), manaDeckText1);
        if (atkDeckText1 != null) atkDeckText1.text = UpdateBonusText(itemStatsCurrent[2], itemStatsCurrent[2].ToString("0.0"), atkDeckText1);
        if (defDeckText1 != null) defDeckText1.text = UpdateBonusText(itemStatsCurrent[3], itemStatsCurrent[3].ToString("0.0"), defDeckText1);
        if (regenHpDeckText1 != null) regenHpDeckText1.text = UpdateBonusText(itemStatsCurrent[4], itemStatsCurrent[4].ToString("0.0"), regenHpDeckText1);
        if (regenManaDeckText1 != null) regenManaDeckText1.text = UpdateBonusText(itemStatsCurrent[5], itemStatsCurrent[5].ToString("0.0"), regenManaDeckText1);
        if (respawnDeckText1 != null) respawnDeckText1.text = UpdateBonusTextforRespawnTime(itemStatsCurrent[6], itemStatsCurrent[6].ToString("0"), respawnDeckText1);
        if (mana2DeckText1 != null) mana2DeckText1.text = UpdateBonusText(itemStatsCurrent[7], itemStatsCurrent[7].ToString("0.0"), mana2DeckText1);

        if (hpDeckText2 != null) hpDeckText2.text = UpdateBonusText(itemStatsCurrent[0], itemStatsCurrent[0].ToString("0.0"), hpDeckText2);
        if (manaDeckText2 != null) manaDeckText2.text = UpdateBonusText(itemStatsCurrent[1], itemStatsCurrent[1].ToString("0.0"), manaDeckText2);
        if (atkDeckText2 != null) atkDeckText2.text = UpdateBonusText(itemStatsCurrent[2], itemStatsCurrent[2].ToString("0.0"), atkDeckText2);
        if (defDeckText2 != null) defDeckText2.text = UpdateBonusText(itemStatsCurrent[3], itemStatsCurrent[3].ToString("0.0"), defDeckText2);
        if (regenHpDeckText2 != null) regenHpDeckText2.text = UpdateBonusText(itemStatsCurrent[4], itemStatsCurrent[4].ToString("0.0"), regenHpDeckText2);
        if (regenManaDeckText2 != null) regenManaDeckText2.text = UpdateBonusText(itemStatsCurrent[5], itemStatsCurrent[5].ToString("0.0"), regenManaDeckText2);
        if (respawnDeckText2 != null) respawnDeckText2.text = UpdateBonusTextforRespawnTime(itemStatsCurrent[6], itemStatsCurrent[6].ToString("0"), respawnDeckText2);
        if (mana2DeckText2 != null) mana2DeckText2.text = UpdateBonusText(itemStatsCurrent[7], itemStatsCurrent[7].ToString("0.0"), mana2DeckText2);

        if (hpDeckText3 != null) hpDeckText3.text = UpdateBonusText(itemStatsCurrent[0], itemStatsCurrent[0].ToString("0.0"), hpDeckText3);
        if (manaDeckText3 != null) manaDeckText3.text = UpdateBonusText(itemStatsCurrent[1], itemStatsCurrent[1].ToString("0.0"), manaDeckText3);
        if (atkDeckText3 != null) atkDeckText3.text = UpdateBonusText(itemStatsCurrent[2], itemStatsCurrent[2].ToString("0.0"), atkDeckText3);
        if (defDeckText3 != null) defDeckText3.text = UpdateBonusText(itemStatsCurrent[3], itemStatsCurrent[3].ToString("0.0"), defDeckText3);
        if (regenHpDeckText3 != null) regenHpDeckText3.text = UpdateBonusText(itemStatsCurrent[4], itemStatsCurrent[4].ToString("0.0"), regenHpDeckText3);
        if (regenManaDeckText3 != null) regenManaDeckText3.text = UpdateBonusText(itemStatsCurrent[5], itemStatsCurrent[5].ToString("0.0"), regenManaDeckText3);
        if (respawnDeckText3 != null) respawnDeckText3.text = UpdateBonusTextforRespawnTime(itemStatsCurrent[6], itemStatsCurrent[6].ToString("0"), respawnDeckText3);
        if (mana2DeckText3 != null) mana2DeckText3.text = UpdateBonusText(itemStatsCurrent[7], itemStatsCurrent[7].ToString("0.0"), mana2DeckText3);

        if (hpPlayText != null) hpPlayText.text = UpdateBonusText(itemStatsCurrent[0], itemStatsCurrent[0].ToString("0.0"), hpPlayText);
        if (manaPlayText != null) manaPlayText.text = UpdateBonusText(itemStatsCurrent[1], itemStatsCurrent[1].ToString("0.0"), manaPlayText);
        if (atkPlayText != null) atkPlayText.text = UpdateBonusText(itemStatsCurrent[2], itemStatsCurrent[2].ToString("0.0"), atkPlayText);
        if (defPlayText != null) defPlayText.text = UpdateBonusText(itemStatsCurrent[3], itemStatsCurrent[3].ToString("0.0"), defPlayText);
        if (regenHpPlayText != null) regenHpPlayText.text = UpdateBonusText(itemStatsCurrent[4], itemStatsCurrent[4].ToString("0.0"), regenHpPlayText);
        if (regenManaPlayText != null) regenManaPlayText.text = UpdateBonusText(itemStatsCurrent[5], itemStatsCurrent[5].ToString("0.0"), regenManaPlayText);
        if (respawnPlayText != null) respawnPlayText.text = UpdateBonusTextforRespawnTime(itemStatsCurrent[6], itemStatsCurrent[6].ToString("0"), respawnPlayText);
        if (mana2PlayText != null) mana2PlayText.text = UpdateBonusText(itemStatsCurrent[7], itemStatsCurrent[7].ToString("0.0"), mana2PlayText);


    }

    public string UpdateBonusText(float bonusValue, string label, TextMeshProUGUI statText)
    {
        string originalText = statText.text;

        // Tìm phần đầu (giá trị gốc) và giữ nguyên
        int colorStartIndex = originalText.IndexOf("<color=");

        // Tách phần gốc và phần màu
        string baseValue = originalText.Substring(0, colorStartIndex);

        // Tạo phần text mới có nội dung cộng thêm
        string newColoredPart = $"<color=#F0DFC5> (+{label})</color>";

        // Cập nhật text với giá trị mới
        statText.text = baseValue + newColoredPart;

        return statText.text;
    }

    public string UpdateBonusTextforRespawnTime(float bonusValue, string label, TextMeshProUGUI statText)
    {
        string originalText = statText.text;

        // Tìm phần đầu (giá trị gốc) và giữ nguyên
        int colorStartIndex = originalText.IndexOf("<color=");

        // Tách phần gốc và phần màu
        string baseValue = originalText.Substring(0, colorStartIndex);

        // Tạo phần text mới có nội dung cộng thêm
        string newColoredPart = $"<color=#F0DFC5> (-{label})</color>";

        // Cập nhật text với giá trị mới
        statText.text = baseValue + newColoredPart;

        return statText.text;
    }

}
