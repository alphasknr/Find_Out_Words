using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class BubbleAnimation : MonoBehaviour
{
   float maxSize = 1.1f;
   float minSize = 0.9f;
   float speed = 0.1f;

    private void OnEnable() {
        StartCoroutine(Bubble());
    }

    IEnumerator Bubble()
    {
        while (true)
        {
            // Use Mathf.PingPong to create a bouncing effect between minSize and maxSize
            float newSize = Mathf.PingPong(Time.time * speed, maxSize - minSize) + minSize;
            this.transform.localScale = new Vector3(newSize, newSize, 1.0f);

            yield return null;
        }
    }
}
