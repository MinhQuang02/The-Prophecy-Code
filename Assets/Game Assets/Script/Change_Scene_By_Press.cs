using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Change_Scene_By_Press : MonoBehaviour
{
    public string sceneToLoad;
    public GameObject PressButton;
    public GameObject ContinueButton;
    public GameObject NewGameButton;
    public GameObject LightEffect;

    // Danh sách các phím cần loại trừ
    private HashSet<KeyCode> excludedKeys = new HashSet<KeyCode>
    {
        KeyCode.LeftAlt, KeyCode.RightAlt,
        KeyCode.LeftControl, KeyCode.RightControl,
        KeyCode.LeftShift, KeyCode.RightShift,
        KeyCode.LeftWindows, KeyCode.RightWindows,
        KeyCode.Tab, KeyCode.Print,
        KeyCode.Menu, KeyCode.Numlock,
        KeyCode.ScrollLock, KeyCode.CapsLock,
        KeyCode.Pause,
        KeyCode.Escape,

        // Loại cả chuột
        KeyCode.Mouse0, KeyCode.Mouse1, KeyCode.Mouse2,
        KeyCode.Mouse3, KeyCode.Mouse4, KeyCode.Mouse5, KeyCode.Mouse6
    };

    void Update()
    {
        foreach (KeyCode key in System.Enum.GetValues(typeof(KeyCode)))
        {
            if (Input.GetKeyDown(key) && !excludedKeys.Contains(key))
            {
                // Loại bỏ Press Button và hiển thị Continue và New Game'
                PressButton.SetActive(false);
                ContinueButton.SetActive(true);
                NewGameButton.SetActive(true);
                LightEffect.SetActive(true);
                break;
            }
        }
    }
    
    // Chuyển việc chuyển screen qua sự lựa chọn từ button
    public void LoadScene()
    {
        SceneManager.LoadScene(sceneToLoad);
    }
}
