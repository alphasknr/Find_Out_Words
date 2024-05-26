using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class PopupAnimation : MonoBehaviour
{
    public GameObject popupWindow;
    public Button closeButton;
    public Button[] moreCloseButtons;
    private float animationDuration = 1f;
    private Vector3 initialScale = new Vector3(0,0,0);
    private Vector3 targetScale = new Vector3(0.85f,0.85f,0.85f);

    private void OnEnable() {
        OpenPopup();
    }

    void Start()
    {
        closeButton.onClick.AddListener(ClosePopup);
        foreach(Button btn in moreCloseButtons){
            btn.onClick.AddListener(ClosePopup);
        }
    }

    public void OpenPopup()
    {
        StartCoroutine(AnimatePopup(initialScale, targetScale, animationDuration, false));
    }

    public void ClosePopup()
    {
        StartCoroutine(AnimatePopup(targetScale, initialScale, animationDuration, true));
    }

    IEnumerator AnimatePopup(Vector2 startScale, Vector2 targetScale, float duration, bool pClose)
    {
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            float t = elapsedTime / duration;
            popupWindow.transform.localScale = Vector3.Lerp(startScale, targetScale, t);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        popupWindow.transform.localScale = targetScale;
        if(pClose){this.gameObject.SetActive(false);}
        
    }
}
