using UnityEngine;
using TMPro;

public class MissionsDatabase : MonoBehaviour
{
    public string[] match_missions_name = new string[15] {
        "01. Triggered upon winning a match without losing any monsters",
        "02. Triggered upon winning 3 consecutive matches",
        "03. Triggered upon playing 5 matches in Challenge mode",
        "04. Triggered upon winning 3 matches using a pure VALORBORN deck",
        "05. Triggered upon winning by emptying the opponent's deck",
        "06. Triggered upon winning a match within 5 turns",
        "07. Triggered upon playing 10 spell cards in a single match",
        "08. Triggered upon winning your first battle",
        "09. Triggered upon dealing a total of 100 damage across all battles",
        "10. Triggered upon summoning 3 evolved monsters in a single match",
        "11. Triggered upon achieving 10 total victories",
        "12. Triggered upon winning a match with 3 or less health remaining",
        "13. Triggered upon dealing direct damage 20 times across multiple battles",
        "14. Triggered upon winning 5 matches using 5 different decks",
        "15. Triggered upon winning a match without playing any spell cards"
    };

    public string[] collection_mission_name = new string[15] {
        "01. Triggered upon obtaining the first card from the shop",
        "02. Triggered upon owning 10 unique cards purchased from the shop",
        "03. Triggered upon owning 5 different items purchased from the shop",
        "04. Triggered upon owning 10 different normal monster cards",
        "05. Triggered upon owning 10 different evolved monster cards",
        "06. Triggered upon owning 10 different slow spell cards",
        "07. Triggered upon owning 10 different fast spell cards",
        "08. Triggered upon owning 50 unique cards of any type",
        "09. Triggered upon owning 20 unique items",
        "10. Triggered upon owning 10 different normal \"VALORBORN\" monster cards",
        "11. Triggered upon owning 10 different evolved \"VALORBORN\" monster cards",
        "12. Triggered upon owning 10 different slow spell cards from \"VALORBORN\"",
        "13. Triggered upon owning 10 different fast spell cards from \"VALORBORN\"",
        "14. Triggered upon owning 10 different \"VALORBORN\" items",
        "15. Triggered upon spending more than 1000 gold in the shop"
    };

    public int[] complete_each_match_mission = new int[15];
    public int[] complete_each_collection_mission = new int[15];
    public int[] target_each_match_mission = new int[15] { 1, 3, 5, 3, 1, 5, 10, 1, 100, 3, 10, 1, 20, 5, 1 };
    public int[] target_each_collection_mission = new int[15] {1, 10, 5, 10, 10, 10, 10, 50, 20, 10, 10, 10, 10, 10, 1000 };
    public int[,] match_reward = new int[15, 3] {
        { 200, 0, 0 },
        { 150, 0, 0 },
        { 100, 100, 0 },
        { 400, 0, 0 },
        { 250, 100, 0 },
        { 100, 0, 0 },
        { 120, 0, 0 },
        { 40, 0, 0 },
        { 200, 0, 0 },
        { 180, 0, 0 },
        { 300, 0, 0 },
        { 200, 0, 0 },
        { 150, 0, 0 },
        { 300, 0, 100 },
        { 220, 0, 0 }
    };
    public int[,] collection_reward = new int[15, 3] {
        { 20, 20, 0 },
        { 70, 70, 0 },
        { 0, 0, 40 },
        { 200, 0, 0 },
        { 200, 0, 0 },
        { 0, 160, 0 },
        { 0, 160, 0 },
        { 500, 400, 0 },
        { 0, 0, 2500 },
        { 1100, 0, 0 },
        { 1100, 0, 0 },
        { 0, 900, 0 },
        { 0, 900, 0 },
        { 0, 0, 2000 },
        { 0, 0, 500 }
    };
    public bool[] check_done_match_mission = new bool[15];
    public bool[] check_done_collection_mission = new bool[15];

    public TextMeshProUGUI[] match_mission_texts = new TextMeshProUGUI[5];
    public TextMeshProUGUI[] collection_mission_texts = new TextMeshProUGUI[5];

    public TextMeshProUGUI[] match_reward_texts = new TextMeshProUGUI[15];
    public TextMeshProUGUI[] collection_reward_texts = new TextMeshProUGUI[15];


    int pageNowForMatchMission = 0;
    int pageMaxForMatchMission = 2;
    int pageNowForCollectionMission = 0;
    int pageMaxForCollectionMission = 2;

    public TextMeshProUGUI PageforMatch;
    public TextMeshProUGUI PageforCollection;

    public TextMeshProUGUI[] statt = new TextMeshProUGUI[6];

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Initialize the target missions
        readCurrentPageForData();
        updateStat();
    }

    public void readCurrentPageForData()
    {
        for (int i = 0; i < 5; i++)
        {
            if (!check_done_match_mission[i + pageNowForMatchMission * 5])
            {
                match_mission_texts[i].text = match_missions_name[i + pageNowForMatchMission * 5] + "    <color=#F0DFC5><" +
                    complete_each_match_mission[i + pageNowForMatchMission * 5] + "/" + target_each_match_mission[i + pageNowForMatchMission * 5] + "></color>";
            }
            else
            {
                match_mission_texts[i].text = match_missions_name[i + pageNowForMatchMission * 5] + "    <color=#F0DFC5><CLAIMED></color>";
            }

            match_reward_texts[i * 3 + 0].text = ToShortStringWithSuffix(match_reward[i + pageNowForMatchMission * 5, 0]);
            match_reward_texts[i * 3 + 1].text = ToShortStringWithSuffix(match_reward[i + pageNowForMatchMission * 5, 1]);
            match_reward_texts[i * 3 + 2].text = ToShortStringWithSuffix(match_reward[i + pageNowForMatchMission * 5, 2]);

            if (!check_done_collection_mission[i + pageNowForCollectionMission * 5])
            {
                collection_mission_texts[i].text = collection_mission_name[i + pageNowForCollectionMission * 5] + "    <color=#F0DFC5><" +
                    complete_each_collection_mission[i + pageNowForCollectionMission * 5] + "/" + target_each_collection_mission[i + pageNowForCollectionMission * 5] + "></color>";
            }
            else
            {
                collection_mission_texts[i].text = collection_mission_name[i + pageNowForCollectionMission * 5] + "    <color=#F0DFC5><CLAIMED></color>";
            }

            collection_reward_texts[i * 3 + 0].text = ToShortStringWithSuffix(collection_reward[i + pageNowForCollectionMission * 5, 0]);
            collection_reward_texts[i * 3 + 1].text = ToShortStringWithSuffix(collection_reward[i + pageNowForCollectionMission * 5, 1]);
            collection_reward_texts[i * 3 + 2].text = ToShortStringWithSuffix(collection_reward[i + pageNowForCollectionMission * 5, 2]);

        }
        PageforMatch.text = "<" + (pageNowForMatchMission + 1) + "/" + (pageMaxForMatchMission + 1) + ">";
        PageforCollection.text = "<" + (pageNowForCollectionMission + 1) + "/" + (pageMaxForCollectionMission + 1) + ">";
    }

    public void updateStat()
    {   
        int completeMatchMission = 0;
        int percentMatchMission = 0;
        int completeCollectionMission = 0;
        int percentCollectionMission = 0;
        for (int i = 0; i < 15; i++)
        {
            if (check_done_match_mission[i])
            {
                completeMatchMission++;
            }
            if (check_done_collection_mission[i])
            {
                completeCollectionMission++;
            }
        }
        if (completeMatchMission > 0)
        {
            percentMatchMission = completeMatchMission * 100 / 15;
        }
        if (completeCollectionMission > 0)
        {
            percentCollectionMission = completeCollectionMission * 100 / 15;
        }
        statt[2].text = completeMatchMission + "/15";
        statt[3].text = percentMatchMission + "%";
        statt[4].text = completeCollectionMission + "/15";
        statt[5].text = percentCollectionMission + "%";
    }

    public void turnLeftMatch()
    {
        if (pageNowForMatchMission > 0)
        {
            pageNowForMatchMission--;
            readCurrentPageForData();
        }
    }

    public void turnRightMatch()
    {
        if (pageNowForMatchMission < pageMaxForMatchMission)
        {
            pageNowForMatchMission++;
            readCurrentPageForData();
        }
    }

    public void turnLeftCollection()
    {
        if (pageNowForCollectionMission > 0)
        {
            pageNowForCollectionMission--;
            readCurrentPageForData();
        }
    }

    public void turnRightCollection()
    {
        if (pageNowForCollectionMission < pageMaxForCollectionMission)
        {
            pageNowForCollectionMission++;
            readCurrentPageForData();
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