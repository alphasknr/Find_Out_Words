using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class AlphaColors : MonoBehaviour
{
    [HideInInspector]
    public Image image; // Reference to the UI Image component
    public float duration = 5f; // Duration of one full cycle of the rainbow colors

    void Start()
    {
        if (image == null)
        {
            image = this.GetComponent<Image>();
        }

        StartCoroutine(ChangeColor());
    }

    IEnumerator ChangeColor()
    {
        while (true)
        {
            float t = Mathf.PingPong(Time.time / duration, 1);
            image.color = Color.HSVToRGB(t, 1, 1); // Using HSV color space for rainbow effect
            yield return null;
        }
    }
}
