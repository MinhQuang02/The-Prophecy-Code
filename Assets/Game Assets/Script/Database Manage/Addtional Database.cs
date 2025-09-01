using UnityEngine;
using TMPro;

public class AddtionalDatabase : MonoBehaviour
{
    public int numberOfMatches;
    public int numberOfWins;
    public int numberOfTurns;
    public int times;

    public TextMeshProUGUI numberOfMatchesText;
    public TextMeshProUGUI numberOfWinsText;
    public TextMeshProUGUI numberOfTurnsText;
    public TextMeshProUGUI timesText;

    void Start()
    {
        string data = PlayerPrefs.GetString("matchInfo");
        string[] parts = data.Split('|');

        // Đọc vào số
        numberOfMatches = int.Parse(parts[0]);
        numberOfWins = int.Parse(parts[1]);
        numberOfTurns = int.Parse(parts[2]);
        times = int.Parse(parts[3]);

        // Cập nhật các TextMeshProUGUI với giá trị đã đọc
        numberOfMatchesText.text = numberOfMatches.ToString();

        // Tính tỷ lệ thắng và cập nhật TextMeshProUGUI
        float winrate = (float)numberOfWins / numberOfMatches * 100f;
        numberOfWinsText.text = winrate.ToString("F2") + "%";

        // Tính số lượt trung bình và cập nhật TextMeshProUGUI
        float avgTurns = (float)numberOfTurns / numberOfMatches;
        numberOfTurnsText.text = avgTurns.ToString("F2") + " turns per match";

        // Chuyển đổi số giây thành phút và giây
        int totalSeconds = times;
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        string timeFormatted = minutes + " min " + seconds + " sec";
        timesText.text = timeFormatted;

    }
}
