using UnityEngine;

public class SettingTurn : MonoBehaviour
{
    public int typeSetting; // 0: Gameplay, 1: Graphics, 2: Audio
    public int index; // Index of the setting to change
    public int numMax;
    public SettingsDatabase settingsDatabase;

    public void turnLeft() 
    { 
        if (typeSetting == 0) // Gameplay
        {
            settingsDatabase.gameplay_settings[index]--;
            if (settingsDatabase.gameplay_settings[index] < 1)
            {
                settingsDatabase.gameplay_settings[index] = numMax;
            }
        }
        else if (typeSetting == 1) // Graphics
        {
            settingsDatabase.graphics_settings[index]--;
            if (settingsDatabase.graphics_settings[index] < 1)
            {
                settingsDatabase.graphics_settings[index] = numMax;
            }
        }
        else if (typeSetting == 2) // Audio
        {
            settingsDatabase.audio_settings[index]--;
            if (settingsDatabase.audio_settings[index] < 1)
            {
                settingsDatabase.audio_settings[index] = numMax;
            }
        }
        settingsDatabase.GenText();
    }

    public void turnRight()
    {   
        if (typeSetting == 0) {
            // Gameplay
            settingsDatabase.gameplay_settings[index]++;
            if (settingsDatabase.gameplay_settings[index] > numMax)
            {
                settingsDatabase.gameplay_settings[index] = 1;
            }
        }
        else if (typeSetting == 1) // Graphics
        {   
            settingsDatabase.graphics_settings[index]++;
            if (settingsDatabase.graphics_settings[index] > numMax)
            {
                settingsDatabase.graphics_settings[index] = 1;
            }
        }
        else if (typeSetting == 2) // Audio
        {
            settingsDatabase.audio_settings[index]++;
            if (settingsDatabase.audio_settings[index] > numMax)
            {
                settingsDatabase.audio_settings[index] = 1;
            }
        }
        settingsDatabase.GenText();
    }

    public void turnLeftForAudio()
    {
        settingsDatabase.audio_settings[index]--;
        if (settingsDatabase.audio_settings[index] < 0)
        {
            settingsDatabase.audio_settings[index] = numMax;
        }
        settingsDatabase.GenText();
    }
    public void turnRightForAudio()
    {
        settingsDatabase.audio_settings[index]++;
        if (settingsDatabase.audio_settings[index] > numMax)
        {
            settingsDatabase.audio_settings[index] = 0;
        }
        settingsDatabase.GenText();
    }
}
