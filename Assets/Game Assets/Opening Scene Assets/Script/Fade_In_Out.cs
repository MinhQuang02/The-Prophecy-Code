using UnityEngine;
using UnityEngine.UI;

public class Fade_In_Out : MonoBehaviour
{
    // This script fades in and out a UI RawImage component over time.
    private RawImage rawImg;
    public float speed = 2f;
    public float minAlpha = 0.2f;
    public float maxAlpha = 1f;

    // Start is called before the first frame update
    void Start()
    {
        rawImg = GetComponent<RawImage>();
    }

    // Update is called once per frame
    void Update()
    {
        if (rawImg != null)
        {
            float t = (Mathf.Sin(Time.time * speed) + 1f) / 2f;
            float alpha = Mathf.Lerp(minAlpha, maxAlpha, t);
            Color c = rawImg.color;
            c.a = alpha;
            rawImg.color = c;
        }
    }
}
