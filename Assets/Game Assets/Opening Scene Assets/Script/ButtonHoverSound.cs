using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonHoverSound : MonoBehaviour, IPointerEnterHandler
{
    public AudioSource audioSource;         // Nguồn phát âm
    public AudioClip hoverSound;            // Âm thanh hover
    public float soundCooldown = 0.1f;      // Thời gian giữa các lần phát

    private float lastSoundTime = -999f;    // Thời điểm phát gần nhất

    // Gọi khi con trỏ chuột di chuyển vào nút
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (audioSource != null && hoverSound != null)
        {
            if (Time.time - lastSoundTime > soundCooldown)
            {
                audioSource.PlayOneShot(hoverSound);
                lastSoundTime = Time.time;
            }
        }
    }
}
