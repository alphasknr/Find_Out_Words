
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class FlowManager: MonoBehaviour
{
    public static FlowManager Instance { get; private set; }
    public GameObject menuScreen, levelScreen, gameScreen, winPopup, failPopup, loadingScreen;
    public GameObject optionsPopup, statsPopup, shopPopup, exitPopup, backPopup, blocker, warningPopup;
    public GameObject menuBtns, genreBtns, livesBox;
    public Sprite[] starSprites; 
    public Image winStarImage;
    public TMP_Text winText, livesText, hintsText, coinsText, warningText;
    public Button coinsBtn, hintCoverBtn;

    void Awake()
    {
        Instance = this;
        LoadPlayerPrefs();
    }

    private void Start() {
        coinsBtn.onClick.AddListener(delegate {shopPopup.SetActive(true);});
        hintCoverBtn.onClick.AddListener(delegate {shopPopup.SetActive(true);});
    }

    public void LoadPlayerPrefs(){
        Eternals.TotalStars = PlayerPrefs.GetInt(Codes.TotalStarsCode);
        Eternals.TotalLevels = PlayerPrefs.GetInt(Codes.TotalLevelsCode);
        Eternals.TotalHints = PlayerPrefs.GetInt(Codes.TotalHintsCode);
        Eternals.TotalCoins = PlayerPrefs.GetInt(Codes.TotalCoinsCode);
        Eternals.BestTime = PlayerPrefs.GetInt(Codes.BestTimeCode);
        Eternals.WorstTime = PlayerPrefs.GetInt(Codes.WorstTimeCode);
        Eternals.Coins = PlayerPrefs.GetInt(Codes.CoinCode);
        Eternals.Hints = PlayerPrefs.GetInt(Codes.HintCode);
        Eternals.Hints = 10;
    }

    public void SavePlayerPrefs(){
        PlayerPrefs.SetInt(Codes.TotalStarsCode, Eternals.TotalStars);
        PlayerPrefs.SetInt(Codes.TotalLevelsCode, Eternals.TotalLevels);
        PlayerPrefs.SetInt(Codes.TotalHintsCode, Eternals.TotalHints);
        PlayerPrefs.SetInt(Codes.TotalCoinsCode, Eternals.TotalCoins);
        PlayerPrefs.SetInt(Codes.BestTimeCode, Eternals.BestTime);
        PlayerPrefs.SetInt(Codes.WorstTimeCode, Eternals.WorstTime);
        PlayerPrefs.SetInt(Codes.CoinCode, Eternals.Coins);
        PlayerPrefs.SetInt(Codes.HintCode, Eternals.Hints);
        LoadPlayerPrefs();
    }

}
