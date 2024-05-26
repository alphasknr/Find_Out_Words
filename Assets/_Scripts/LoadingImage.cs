using UnityEngine;
using UnityEngine.UI;

public class LoadingImage : MonoBehaviour
{
    public float rotationSpeed = 150f; // Speed of rotation
    public float rotationLimit = 360f; // Limit of rotation angle in degrees
    public float colorChangeSpeed = 1f; // Speed of color change

    private float currentAngle = 0f;
    private bool rotatingForward = true;
    private Image imageComponent;
    private float colorTimer = 0f;

    void Start()
    {
        imageComponent = GetComponent<Image>();
        if (imageComponent == null)
        {
            Debug.LogError("This script needs to be attached to a GameObject with an Image component.");
        }
    }

    void Update()
    {
        // Rotate the image
        RotateImage();

        // Change the color
        ChangeColor();
    }

    void RotateImage()
    {
        // Determine the rotation direction
        float rotationDirection = rotatingForward ? 1 : -1;

        // Calculate the new angle
        currentAngle += rotationDirection * rotationSpeed * Time.deltaTime;

        // Rotate the image
        transform.rotation = Quaternion.Euler(0, 0, currentAngle);

        // Check if the angle has exceeded the rotation limit
        if (Mathf.Abs(currentAngle) >= rotationLimit)
        {
            rotatingForward = !rotatingForward; // Change rotation direction
        }
    }

    void ChangeColor()
    {
        colorTimer += Time.deltaTime * colorChangeSpeed;
        imageComponent.color = Color.Lerp(Color.red, Color.blue, Mathf.PingPong(colorTimer, 1));

        // Creating a rainbow effect
        float t = Mathf.PingPong(colorTimer, 1f);
        imageComponent.color = Color.HSVToRGB(t, 1f, 1f);
    }
}
