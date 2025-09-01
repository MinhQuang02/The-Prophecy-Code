using UnityEngine;

public class OpenWebLink : MonoBehaviour
{
    public void OpenWebsite(string url)
    {
        Application.OpenURL(url); // ← Đặt link bạn muốn mở
    }
}
