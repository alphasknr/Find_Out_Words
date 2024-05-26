using UnityEngine;

public class MoveAndFade : MonoBehaviour
{
    Vector3 origin;
    public Transform targetPosition; 
    public CanvasGroup canvasGroup;
    public float speed = 1f, fadeSpeed = 0.5f;

    private void Start() {
        origin = transform.position;
    }

    private void Update()
    {
        Vector3 direction = targetPosition.position - transform.position;
        direction.Normalize();
        transform.position += direction * speed * Time.deltaTime;
        if (canvasGroup != null)
        {
            // Decrease the alpha value towards 0.7
            canvasGroup.alpha = Mathf.MoveTowards(canvasGroup.alpha, 0.3f, fadeSpeed * Time.deltaTime);
        }
        if (Vector3.Distance(transform.position, targetPosition.position) < 50f)
        {
            gameObject.SetActive(false);
            canvasGroup.alpha = 1f;
            transform.position = origin;
        }
    }
}
