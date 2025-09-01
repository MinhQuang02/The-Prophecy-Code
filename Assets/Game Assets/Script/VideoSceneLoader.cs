using UnityEngine;
using System.Collections;

public class VideoSceneLoader : MonoBehaviour
{
    public GameObject blackScreen;      // Panel đen
    public AudioSource backgroundMusic; // Nhạc nền
    public float delayTime = 2f;        // Thời gian chờ panel

    void Start()
    {
        backgroundMusic.Stop();                 // Đảm bảo chưa phát
        StartCoroutine(WaitAndStartMusic());
    }

    IEnumerator WaitAndStartMusic()
    {
        yield return new WaitForSeconds(delayTime);

        blackScreen.SetActive(false);           // Ẩn panel đen
        backgroundMusic.Play();                 // Phát nhạc sau khi panel biến mất
    }
}
