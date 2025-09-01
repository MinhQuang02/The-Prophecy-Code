using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class FirstPlayTime : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Button myButton;

    void Start()
    {
        int firstPlay = PlayerPrefs.GetInt("firstTime", 1);
        if (firstPlay == 1)
        {
            myButton.interactable = false;
        }
    }

    // This method is called when the "New Game" button is clicked
    public void NewGameMenu()
    {
        // Hiển thị thông báo xác nhận
        PlayerPrefs.DeleteAll();
        PlayerPrefs.SetInt("firstTime", 0);

        // Đặt PlayerPrefs mặc định cho người chơi mới
        PlayerPrefs.SetString("level1", "5.2|4.8|0.8|1.3|0.3|0.2|1|0.0|1297");
        PlayerPrefs.SetString("level2", "5.3|4.9|0.8|1.3|0.3|0.2|1|0.0|1440");
        PlayerPrefs.SetString("level3", "5.4|5.0|0.8|1.4|0.4|0.3|1|0.1|1541");
        PlayerPrefs.SetString("level4", "5.5|5.2|0.9|1.4|0.4|0.3|2|0.1|1621");
        PlayerPrefs.SetString("level5", "5.7|5.3|0.9|1.4|0.5|0.3|2|0.1|1687");
        PlayerPrefs.SetString("level6", "5.8|5.4|0.9|1.5|0.5|0.4|2|0.2|1744");
        PlayerPrefs.SetString("level7", "5.9|5.5|0.9|1.5|0.6|0.4|3|0.2|1796");
        PlayerPrefs.SetString("level8", "6.0|5.6|0.9|1.5|0.6|0.4|3|0.3|1841");
        PlayerPrefs.SetString("level9", "6.1|5.8|1.0|1.6|0.6|0.5|3|0.3|1882");
        PlayerPrefs.SetString("level10", "6.2|5.9|1.0|1.6|0.7|0.5|3|0.3|1920");
        PlayerPrefs.SetString("level11", "6.4|6.0|1.0|1.6|0.7|0.5|4|0.4|1956");
        PlayerPrefs.SetString("level12", "6.5|6.1|1.0|1.6|0.8|0.5|4|0.4|1989");
        PlayerPrefs.SetString("level13", "6.6|6.3|1.1|1.7|0.8|0.6|4|0.4|2019");
        PlayerPrefs.SetString("level14", "6.7|6.4|1.1|1.7|0.8|0.6|4|0.5|2049");
        PlayerPrefs.SetString("level15", "6.8|6.5|1.1|1.7|0.9|0.6|5|0.5|2076");
        PlayerPrefs.SetString("level16", "6.9|6.6|1.1|1.8|0.9|0.7|5|0.6|2102");
        PlayerPrefs.SetString("level17", "7.1|6.7|1.1|1.8|1.0|0.7|5|0.6|2127");
        PlayerPrefs.SetString("level18", "7.2|6.9|1.2|1.8|1.0|0.7|5|0.6|2151");
        PlayerPrefs.SetString("level19", "7.3|7.0|1.2|1.9|1.1|0.8|6|0.7|2173");
        PlayerPrefs.SetString("level20", "7.4|7.1|1.2|1.9|1.1|0.8|6|0.7|8888");

        PlayerPrefs.SetString("player_status", "5.2|4.8|0.8|1.3|0.3|0.2|1|0.0|1297|1|847");
        PlayerPrefs.SetString("MyCards", "1:2|2:0|3:2|4:1|5:3|6:0|7:1|8:1|9:0|10:0|11:0|12:1|13:0|14:0|15:0|16:1|17:0|18:0|19:0|20:0|21:0|22:0|23:0|24:1|25:0|26:0|27:1|28:0|29:1|30:1|31:0|32:0|33:0|34:0|35:1|36:0|37:0|38:1|39:1|40:0|41:0|42:1|43:0|44:0|45:0|46:0|47:1|48:0|49:1|50:0|51:0|52:0|53:1|54:0|55:0|56:0|57:0|58:0|59:1|60:0|61:1|62:0|63:0|64:0|65:0|66:0|67:0|68:1|69:1|70:1|71:1|72:1|73:8|74:1|75:1|76:1|77:1|78:1|79:3|80:3|81:1|82:1|83:1|84:1|85:1|86:1|87:1|88:1|89:1|90:1|91:1|92:1|93:0|94:0|95:0|96:0|97:0|98:0|99:0|100:0|101:0|102:1|103:10|104:10|105:0|106:0|107:2");
        PlayerPrefs.SetString("myItems", "1:0|2:5|3:0|4:0|5:1|6:1|7:2|8:0|9:1|10:0|11:1|12:1|13:0|14:1|15:0|16:0|17:2|18:0|19:0|20:0|21:0|22:0|23:0");
        PlayerPrefs.SetString("matchInfo", "15|11|100|500");
        PlayerPrefs.SetString("deck_0", "1|1|3|5|7|8|68|69|70|71|72|73|74|75|76|77|78|79|80|81|82|83|84|85|86|87|88|89|90|91|92|2|2|7|11|12");
        PlayerPrefs.SetString("deck_1", "1|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0");
        PlayerPrefs.SetString("deck_2", "0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0");
        PlayerPrefs.SetString("deck_3", "0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0");
        PlayerPrefs.SetString("deck_4", "0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0");
        PlayerPrefs.SetString("deck_5", "0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0");
        PlayerPrefs.SetString("deck_6", "0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0");
        PlayerPrefs.SetString("deck_7", "0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0");
        PlayerPrefs.SetString("deck_8", "1|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0");
        PlayerPrefs.SetString("deck_9", "0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0");

        PlayerPrefs.SetString("settings", "2|1|2|2|2|1|3|1|1|3|100|80|80|80|1");
        PlayerPrefs.SetString("missions", "");

        PlayerPrefs.SetInt("gold", 1220);
        PlayerPrefs.SetInt("purple", 780);
        PlayerPrefs.SetInt("blue", 820);

        PlayerPrefs.Save();
    }
}
