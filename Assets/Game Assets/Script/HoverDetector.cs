using UnityEngine;
using UnityEngine.EventSystems;

public class HoverDetector : MonoBehaviour, IPointerEnterHandler
{
    public float locationOfLightEffect;         // Vị trí Y khi hover
    public GameObject lightEffect;              // Hiệu ứng ánh sáng
    public AudioSource audioSource;             // AudioSource phát âm
    public AudioClip hoverSound;                // Âm thanh khi hover
    public float soundCooldown = 0.1f;          // Thời gian chống đè âm

    private float lastSoundTime = -999f;        // Lưu thời gian phát âm gần nhất

    public void OnPointerEnter(PointerEventData eventData)
    {
        // Di chuyển lightEffect đến vị trí mới (hover)
        if (lightEffect != null)
        {
            lightEffect.transform.localPosition = new Vector3(
                lightEffect.transform.localPosition.x,
                locationOfLightEffect,
                lightEffect.transform.localPosition.z
            );
        }

        // Phát âm thanh nếu đủ thời gian cooldown
        if (audioSource != null && hoverSound != null)
        {
            if (Time.time - lastSoundTime > soundCooldown)
            {
                audioSource.PlayOneShot(hoverSound);
                lastSoundTime = Time.time;
            }
        }
    }

    // Không cần OnPointerExit nữa, vì không trả vị trí
}
