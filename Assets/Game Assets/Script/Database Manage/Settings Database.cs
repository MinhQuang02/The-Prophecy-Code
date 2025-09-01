using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class SettingsDatabase : MonoBehaviour
{
    public int[] gameplay_settings = new int[5];
    public TextMeshProUGUI[] gameplay_text = new TextMeshProUGUI[5];
    public TextMeshProUGUI[] gameplay_text_full = new TextMeshProUGUI[5];

    public int[] graphics_settings = new int[5];
    public TextMeshProUGUI[] graphics_text = new TextMeshProUGUI[5];
    public TextMeshProUGUI[] graphics_text_full = new TextMeshProUGUI[5];

    public int[] audio_settings = new int[5];
    public TextMeshProUGUI[] audio_text = new TextMeshProUGUI[5];
    public TextMeshProUGUI[] audio_text_full = new TextMeshProUGUI[5];

    public Scrollbar[] sound1Scrollbar = new Scrollbar[4];
    public AudioSource audioSource1;
    public AudioSource audioSource2;
    public AudioSource audioSource3;


    void Start()
    {
        string rawData = PlayerPrefs.GetString("settings"); // fallback nếu chưa có

        string[] values = rawData.Split('|');
        if (values.Length == 15)
        {
            for (int i = 0; i < 5; i++)
            {
                gameplay_settings[i] = int.Parse(values[i]);
                graphics_settings[i] = int.Parse(values[i + 5]);
                audio_settings[i] = int.Parse(values[i + 10]);
            }
        }

        GenText();
    }

    public void GenText()
    {
        // Gameplay Settings

        // 0
        if (gameplay_settings[0] == 1)
        {
            gameplay_text[0].text = "Left Click";
            string fullText = gameplay_text_full[0].text;
            int endIndex = fullText.IndexOf("</color>") + "</color>".Length;
            string prefix = fullText.Substring(0, endIndex);
            gameplay_text_full[0].text = prefix + " Left Click";
        }
        else if (gameplay_settings[0] == 2)
        {
            gameplay_text[0].text = "Right Click";
            string fullText = gameplay_text_full[0].text;
            int endIndex = fullText.IndexOf("</color>") + "</color>".Length;
            string prefix = fullText.Substring(0, endIndex);
            gameplay_text_full[0].text = prefix + " Right Click";
        }

        // 1
        if (gameplay_settings[1] == 1)
        {
            gameplay_text[1].text = "Left Click";
            string fullText = gameplay_text_full[1].text;
            int endIndex = fullText.IndexOf("</color>") + "</color>".Length;
            string prefix = fullText.Substring(0, endIndex);
            gameplay_text_full[1].text = prefix + " Left Click";
        }
        else if (gameplay_settings[1] == 2)
        {
            gameplay_text[1].text = "Right Click";
            string fullText = gameplay_text_full[1].text;
            int endIndex = fullText.IndexOf("</color>") + "</color>".Length;
            string prefix = fullText.Substring(0, endIndex);
            gameplay_text_full[1].text = prefix + " Right Click";
        }

        // 2
        if (gameplay_settings[2] == 1)
        {
            gameplay_text[2].text = "Off";
            string fullText = gameplay_text_full[2].text;
            int endIndex = fullText.IndexOf("</color>") + "</color>".Length;
            string prefix = fullText.Substring(0, endIndex);
            gameplay_text_full[2].text = prefix + " Off";
        }
        else if (gameplay_settings[2] == 2)
        {
            gameplay_text[2].text = "Auto";
            string fullText = gameplay_text_full[2].text;
            int endIndex = fullText.IndexOf("</color>") + "</color>".Length;
            string prefix = fullText.Substring(0, endIndex);
            gameplay_text_full[2].text = prefix + " Auto";
        }
        else if (gameplay_settings[2] == 3)
        {
            gameplay_text[2].text = "On";
            string fullText = gameplay_text_full[2].text;
            int endIndex = fullText.IndexOf("</color>") + "</color>".Length;
            string prefix = fullText.Substring(0, endIndex);
            gameplay_text_full[2].text = prefix + " On";
        }

        // 3
        if (gameplay_settings[3] == 1)
        {
            gameplay_text[3].text = "Off";
            string fullText = gameplay_text_full[3].text;
            int endIndex = fullText.IndexOf("</color>") + "</color>".Length;
            string prefix = fullText.Substring(0, endIndex);
            gameplay_text_full[3].text = prefix + " Off";
        }
        else if (gameplay_settings[3] == 2)
        {
            gameplay_text[3].text = "On";
            string fullText = gameplay_text_full[3].text;
            int endIndex = fullText.IndexOf("</color>") + "</color>".Length;
            string prefix = fullText.Substring(0, endIndex);
            gameplay_text_full[3].text = prefix + " On";
        }

        // 4
        if (gameplay_settings[4] == 1)
        {
            gameplay_text[4].text = "0.5x";
            string fullText = gameplay_text_full[4].text;
            int endIndex = fullText.IndexOf("</color>") + "</color>".Length;
            string prefix = fullText.Substring(0, endIndex);
            gameplay_text_full[4].text = prefix + " 0.5x";
        }
        else if (gameplay_settings[4] == 2)
        {
            gameplay_text[4].text = "1x";
            string fullText = gameplay_text_full[4].text;
            int endIndex = fullText.IndexOf("</color>") + "</color>".Length;
            string prefix = fullText.Substring(0, endIndex);
            gameplay_text_full[4].text = prefix + " 1x";
        }
        else if (gameplay_settings[4] == 3)
        {
            gameplay_text[4].text = "2x";
            string fullText = gameplay_text_full[4].text;
            int endIndex = fullText.IndexOf("</color>") + "</color>".Length;
            string prefix = fullText.Substring(0, endIndex);
            gameplay_text_full[4].text = prefix + " 2x";
        }

        // Graphics Settings
        // 0
        if (graphics_settings[0] == 1)
        {   
            graphics_text[0].text = "Fullscreen";
            Screen.SetResolution(Display.main.systemWidth, Display.main.systemHeight, FullScreenMode.FullScreenWindow);
            string fullText = graphics_text_full[0].text;
            int endIndex = fullText.IndexOf("</color>") + "</color>".Length;
            string prefix = fullText.Substring(0, endIndex);
            graphics_text_full[0].text = prefix + " Fullscreen";
        }
        else if (graphics_settings[0] == 2)
        {
            graphics_text[0].text = "Windowed";
            Screen.SetResolution(1280, 720, FullScreenMode.Windowed); // Kích thước cố định
            string fullText = graphics_text_full[0].text;
            int endIndex = fullText.IndexOf("</color>") + "</color>".Length;
            string prefix = fullText.Substring(0, endIndex);
            graphics_text_full[0].text = prefix + " Windowed";
        }

        // 1
        if (graphics_settings[1] == 1)
        {
            graphics_text[1].text = "Low";
            QualitySettings.SetQualityLevel(0);  // hoặc tên tương ứng trong project bạn
            string fullText = graphics_text_full[1].text;
            int endIndex = fullText.IndexOf("</color>") + "</color>".Length;
            string prefix = fullText.Substring(0, endIndex);
            graphics_text_full[1].text = prefix + " Low";
        }
        else if (graphics_settings[1] == 2)
        {
            graphics_text[1].text = "Medium";
            QualitySettings.SetQualityLevel(2);
            string fullText = graphics_text_full[1].text;
            int endIndex = fullText.IndexOf("</color>") + "</color>".Length;
            string prefix = fullText.Substring(0, endIndex);
            graphics_text_full[1].text = prefix + " Medium";
        }
        else if (graphics_settings[1] == 3)
        {
            graphics_text[1].text = "High";
            QualitySettings.SetQualityLevel(4);
            string fullText = graphics_text_full[1].text;
            int endIndex = fullText.IndexOf("</color>") + "</color>".Length;
            string prefix = fullText.Substring(0, endIndex);
            graphics_text_full[1].text = prefix + " High";
        }
        else if (graphics_settings[1] == 4)
        {
            graphics_text[1].text = "Ultra";
            QualitySettings.SetQualityLevel(5);
            string fullText = graphics_text_full[1].text;
            int endIndex = fullText.IndexOf("</color>") + "</color>".Length;
            string prefix = fullText.Substring(0, endIndex);
            graphics_text_full[1].text = prefix + " Ultra";
        }


        // 2
        if (graphics_settings[2] == 1)
        {
            graphics_text[2].text = "Off";
            QualitySettings.vSyncCount = 0;
            string fullText = graphics_text_full[2].text;
            int endIndex = fullText.IndexOf("</color>") + "</color>".Length;
            string prefix = fullText.Substring(0, endIndex);
            graphics_text_full[2].text = prefix + " Off";
        }
        else if (graphics_settings[2] == 2)
        {
            graphics_text[2].text = "On";
            QualitySettings.vSyncCount = 1;
            string fullText = graphics_text_full[2].text;
            int endIndex = fullText.IndexOf("</color>") + "</color>".Length;
            string prefix = fullText.Substring(0, endIndex);
            graphics_text_full[2].text = prefix + " On";
        }


        // 3
        if (graphics_settings[3] == 1)
        {
            graphics_text[3].text = "30 FPS";
            Application.targetFrameRate = 30;
            string fullText = graphics_text_full[3].text;
            int endIndex = fullText.IndexOf("</color>") + "</color>".Length;
            string prefix = fullText.Substring(0, endIndex);
            graphics_text_full[3].text = prefix + " 30 FPS";
        }
        else if (graphics_settings[3] == 2)
        {
            graphics_text[3].text = "60 FPS";
            Application.targetFrameRate = 60;
            string fullText = graphics_text_full[3].text;
            int endIndex = fullText.IndexOf("</color>") + "</color>".Length;
            string prefix = fullText.Substring(0, endIndex);
            graphics_text_full[3].text = prefix + " 60 FPS";
        }
        else if (graphics_settings[3] == 3)
        {
            graphics_text[3].text = "120 FPS";
            Application.targetFrameRate = 120;
            string fullText = graphics_text_full[3].text;
            int endIndex = fullText.IndexOf("</color>") + "</color>".Length;
            string prefix = fullText.Substring(0, endIndex);
            graphics_text_full[3].text = prefix + " 120 FPS";
        }


        // 4
        if (graphics_settings[4] == 1)
        {
            graphics_text[4].text = "Low";
            string fullText = graphics_text_full[4].text;
            int endIndex = fullText.IndexOf("</color>") + "</color>".Length;
            string prefix = fullText.Substring(0, endIndex);
            graphics_text_full[4].text = prefix + " Low";
        }
        else if (graphics_settings[4] == 2)
        {
            graphics_text[4].text = "Medium";
            string fullText = graphics_text_full[4].text;
            int endIndex = fullText.IndexOf("</color>") + "</color>".Length;
            string prefix = fullText.Substring(0, endIndex);
            graphics_text_full[4].text = prefix + " Medium";
        }
        else if (graphics_settings[4] == 3)
        {
            graphics_text[4].text = "High";
            string fullText = graphics_text_full[4].text;
            int endIndex = fullText.IndexOf("</color>") + "</color>".Length;
            string prefix = fullText.Substring(0, endIndex);
            graphics_text_full[4].text = prefix + " High";
        }
        else if (graphics_settings[4] == 4)
        {
            graphics_text[4].text = "Ultra";
            string fullText = graphics_text_full[4].text;
            int endIndex = fullText.IndexOf("</color>") + "</color>".Length;
            string prefix = fullText.Substring(0, endIndex);
            graphics_text_full[4].text = prefix + " Ultra";
        }

        // Audio Settings
        // 0
        audio_text[0].text = audio_settings[0].ToString() + "%";
        // Set the scrollbar value for sound 1s
        sound1Scrollbar[0].value = audio_settings[0] / 100f;
        // 1
        audio_text[1].text = audio_settings[1].ToString() + "%";
        // Set the scrollbar value for sound 2
        sound1Scrollbar[1].value = audio_settings[1] / 100f;
        // 2
        audio_text[2].text = audio_settings[2].ToString() + "%";
        // Set the scrollbar value for sound 3
        sound1Scrollbar[2].value = audio_settings[2] / 100f;
        // 3
        audio_text[3].text = audio_settings[3].ToString() + "%";
        // Set the scrollbar value for sound 4
        sound1Scrollbar[3].value = audio_settings[3] / 100f;

        // 4
        if (audio_settings[4] == 1)
        {
            audio_text[4].text = "Off"; // Không tắt khi minimized
            Application.runInBackground = true; // Tiếp tục chạy kể cả khi mất focus
            AudioListener.pause = false; // Không tự động tắt âm
            string fullText = audio_text_full[4].text;
            int endIndex = fullText.IndexOf("</color>") + "</color>".Length;
            string prefix = fullText.Substring(0, endIndex);
            audio_text_full[4].text = prefix + " Off"; // Cập nhật văn bản đầy đủ
        }
        else if (audio_settings[4] == 2)
        {
            audio_text[4].text = "On"; // Tắt âm thanh khi minimized
            Application.runInBackground = false; // Ngưng chạy khi mất focus
                                                 // Unity sẽ tự động mute khi không focus nếu runInBackground = false
            string fullText = audio_text_full[4].text;
            int endIndex = fullText.IndexOf("</color>") + "</color>".Length;
            string prefix = fullText.Substring(0, endIndex);
            audio_text_full[4].text = prefix + " On"; // Cập nhật văn bản đầy đủ
        }
    }

    public void updateSound1(float value)
    {
        audio_settings[0] = Mathf.RoundToInt(value * 100);
        audio_text[0].text = audio_settings[0].ToString() + "%";
        // Cập nhật âm lượng cho cả 3 audio sources
        audioSource1.volume = (audio_settings[1] / 100f) * (audio_settings[0] / 100f);
        audioSource2.volume = (audio_settings[2] / 100f) * (audio_settings[0] / 100f);
        audioSource3.volume = (audio_settings[3] / 100f) * (audio_settings[0] / 100f);

        string fullText = audio_text_full[0].text;
        int endIndex = fullText.IndexOf("</color>") + "</color>".Length;
        string prefix = fullText.Substring(0, endIndex);
        audio_text_full[0].text = prefix + " " + audio_settings[0].ToString() + "%"; // Cập nhật văn bản đầy đủ
    }

    public void updateSound2(float value)
    {
        audio_settings[1] = Mathf.RoundToInt(value * 100);
        audio_text[1].text = audio_settings[1].ToString() + "%";
        // Cập nhật âm lượng cho audioSource1
        audioSource1.volume = (audio_settings[1] / 100f) * (audio_settings[0] / 100f);
        string fullText = audio_text_full[1].text;
        int endIndex = fullText.IndexOf("</color>") + "</color>".Length;
        string prefix = fullText.Substring(0, endIndex);
        audio_text_full[1].text = prefix + " " + audio_settings[1].ToString() + "%"; // Cập nhật văn bản đầy đủ
    }

    public void updateSound3(float value)
    {
        audio_settings[2] = Mathf.RoundToInt(value * 100);
        audio_text[2].text = audio_settings[2].ToString() + "%";
        // Cập nhật âm lượng cho audioSource2
        audioSource2.volume = (audio_settings[2] / 100f) * (audio_settings[0] / 100f);
        string fullText = audio_text_full[2].text;
        int endIndex = fullText.IndexOf("</color>") + "</color>".Length;
        string prefix = fullText.Substring(0, endIndex);
        audio_text_full[2].text = prefix + " " + audio_settings[2].ToString() + "%"; // Cập nhật văn bản đầy đủ
    }

    public void updateSound4(float value)
    {
        audio_settings[3] = Mathf.RoundToInt(value * 100);
        audio_text[3].text = audio_settings[3].ToString() + "%";
        // Cập nhật âm lượng cho audioSource3
        audioSource3.volume = (audio_settings[3] / 100f) * (audio_settings[0] / 100f);
        string fullText = audio_text_full[3].text;
        int endIndex = fullText.IndexOf("</color>") + "</color>".Length;
        string prefix = fullText.Substring(0, endIndex);
        audio_text_full[3].text = prefix + " " + audio_settings[3].ToString() + "%"; // Cập nhật văn bản đầy đủ
    }

    public void SaveButtonToPref()
    {
        string rawData = "";
        for (int i = 0; i < 5; i++)
        {
            rawData += gameplay_settings[i].ToString() + "|";
        }
        for (int i = 0; i < 5; i++)
        {
            rawData += graphics_settings[i].ToString() + "|";
        }
        for (int i = 0; i < 4; i++)
        {
            rawData += audio_settings[i].ToString() + "|";
        }
        rawData += audio_settings[4].ToString();
        PlayerPrefs.SetString("settings", rawData);
        PlayerPrefs.Save();
    }

    public void ResetButtonToPref()
    {
        // Gameplay Settings
        gameplay_settings[0] = 2; // Right Click
        gameplay_settings[1] = 1; // Left Click
        gameplay_settings[2] = 2; // Auto
        gameplay_settings[3] = 2; // On
        gameplay_settings[4] = 2; // 1x

        // Graphics Settings
        graphics_settings[0] = 1; // Fullscreen
        graphics_settings[1] = 3; // High
        graphics_settings[2] = 1; // Off
        graphics_settings[3] = 1; // 30 FPS
        graphics_settings[4] = 3; // High

        // Audio Settings
        audio_settings[0] = 100; // 100%
        audio_settings[1] = 80; // 80%
        audio_settings[2] = 80; // 80%
        audio_settings[3] = 80; // 80%
        audio_settings[4] = 1; // Off

        // Cập nhật lại giao diện
        GenText();
    }
}
