using TMPro;
using UnityEngine;

public class NotificationManage : MonoBehaviour
{   
    public TextMeshProUGUI notificationText; // Text to display in the notification

    public void changeMessage(string message)
    {
        // Di chuyển vị trí local của object hiện tại tới vị trí x = 2776, y = 1570.2
        transform.localPosition = new Vector3(2776f, 1570.2f, transform.localPosition.z);
        notificationText.text = message;
    }
}
