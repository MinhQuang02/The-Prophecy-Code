using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayDatabase : MonoBehaviour
{
    public DeckDatabase ddtb;

    public RawImage[] cardsImage = new RawImage[10];
    public RawImage[] itemsImage = new RawImage[5];
    public int pageNow = 1;
    public int pageMax = 1;

    public TextMeshProUGUI[] CardName = new TextMeshProUGUI[10];
    public TextMeshProUGUI[] CardRemain = new TextMeshProUGUI[10];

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
                if (firstIndex - 1 < ddtb.numberOfCardsInDeck)
                {
                    Database dtb = ddtb.database.GetComponent<Database>();
                    cardsImage[i].texture = dtb.cardsImage[ddtb.deckCardIDs[ddtb.currentDeck, firstIndex]];
                    cardsImage[i].color = new Color(1, 1, 1, 1f); // Đặt lại màu về bình thường

                    string fullName = ddtb.cdtb.cardNamesSimplified[ddtb.deckCardIDs[ddtb.currentDeck, firstIndex]];

                    // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                    int spaceIndex = fullName.IndexOf(' ');
                    string codePart = fullName.Substring(0, spaceIndex);
                    string namePart = fullName.Substring(spaceIndex + 1);
                    CardName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";

                    // Cập nhật số lượng thẻ
                    int cardID = ddtb.deckCardIDs[ddtb.currentDeck, firstIndex];
                    int cardCount = ddtb.cdtb.cardCollection[cardID];
                    CardRemain[i].text = "COLLECTION: " + cardCount.ToString();
                }
                else
                {
                    // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                    cardsImage[i].color = new Color(1, 1, 1, 0f);

                    CardName[i].text = "00. <color=#DAC8B3>None of Card"; // Đổi tên thành "00. None of Card"
                    CardRemain[i].text = "COLLECTION: None"; // Đặt số lượng là 0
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
                if (firstIndex - 1 < ddtb.numberOfCardsInDeck)
                {
                    Database dtb = ddtb.database.GetComponent<Database>();
                    cardsImage[i].texture = dtb.cardsImage[ddtb.deckCardIDs[ddtb.currentDeck, firstIndex]];
                    cardsImage[i].color = new Color(1, 1, 1, 1f); // Đặt lại màu về bình thường

                    string fullName = ddtb.cdtb.cardNamesSimplified[ddtb.deckCardIDs[ddtb.currentDeck, firstIndex]];

                    // Tìm vị trí khoảng trắng đầu tiên sau phần đánh số và đuềb kahu
                    int spaceIndex = fullName.IndexOf(' ');
                    string codePart = fullName.Substring(0, spaceIndex);
                    string namePart = fullName.Substring(spaceIndex + 1);
                    CardName[i].text = codePart + " <color=#DAC8B3>" + namePart + "</color>";
                }
                else
                {
                    // Nếu không có đủ lá bài, làm màu của ô đó thành transparent
                    cardsImage[i].color = new Color(1, 1, 1, 0f);

                    CardName[i].text = "00. <color=#DAC8B3>None of Card"; // Đổi tên thành "00. None of Card"
                }
            }
        }
    }
}
