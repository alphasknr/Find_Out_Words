using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Level : MonoBehaviour
{
    public Image levelBg, levelStars;
    public TMP_Text lvlName, lvlNumber;
    public GameObject cover;

    private void Start() {
        levelBg.GetComponent<Button>().onClick.RemoveAllListeners();
        levelBg.GetComponent<Button>().onClick.AddListener(delegate{FindAnyObjectByType<LevelHandler>().OnLevelClicked();});
    }
}
