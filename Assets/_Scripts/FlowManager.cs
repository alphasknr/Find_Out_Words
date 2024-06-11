
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class FlowManager: MonoBehaviour
{
    public static FlowManager Instance { get; private set; }
    public GameObject menuScreen, levelScreen, gameScreen, winPopup, failPopup, loadingScreen, themesPopup;
    public GameObject optionsPopup, statsPopup, shopPopup, exitPopup, backPopup, blocker, warningPopup;
    public GameObject menuBtns, genreBtns, livesBox, rewardPopup, afterSalePopup;
    public Sprite[] starSprites; 
    public Image winStarImage;
    public TMP_Text winText, livesText, hintsText, coinsText, warningText, afterSalesText;
    public TMP_Text totalLevels, totalStars, bestTime, worstTime, totalHints, totalCoins;
    public Button coinsBtn, hintCoverBtn;
    public Button optionBtn1, statsBtn, shopBtn, rateBtn, moreBtn1, themeBtn;
    public Button optionBtn2, statsBtn1, shopBtn1, rateBtn1;
    public Sprite levelBgSprite;

    void Awake()
    {
        Instance = this;
        LoadPlayerPrefs();
        Eternals.Hints = 10;
    }

    private void Start() {
        coinsBtn.onClick.AddListener(delegate {shopPopup.SetActive(true);});
        hintCoverBtn.onClick.AddListener(delegate {shopPopup.SetActive(true);});
        optionBtn1.onClick.AddListener(delegate {optionsPopup.SetActive(true);});
        optionBtn2.onClick.AddListener(delegate {optionsPopup.SetActive(true);});
        statsBtn.onClick.AddListener(OpenStatsPopup);
        statsBtn1.onClick.AddListener(OpenStatsPopup);
        shopBtn.onClick.AddListener(delegate {shopPopup.SetActive(true);});
        shopBtn1.onClick.AddListener(delegate {shopPopup.SetActive(true);});
        moreBtn1.onClick.AddListener(delegate {Application.OpenURL("");});
        themeBtn.onClick.AddListener(delegate {themesPopup.SetActive(true);});
        rateBtn.onClick.AddListener(delegate {Application.OpenURL("");});
        rateBtn1.onClick.AddListener(delegate {Application.OpenURL("");});
    }

    public void LoadPlayerPrefs(){
        Eternals.TotalStars = PlayerPrefs.GetInt(Codes.TotalStarsCode);
        Eternals.TotalLevels = PlayerPrefs.GetInt(Codes.TotalLevelsCode);
        Eternals.TotalHints = PlayerPrefs.GetInt(Codes.TotalHintsCode);
        Eternals.TotalCoins = PlayerPrefs.GetInt(Codes.TotalCoinsCode,0);
        Eternals.BestTime = PlayerPrefs.GetInt(Codes.BestTimeCode);
        Eternals.WorstTime = PlayerPrefs.GetInt(Codes.WorstTimeCode);
        Eternals.Coins = PlayerPrefs.GetInt(Codes.CoinCode);
        Eternals.Hints = PlayerPrefs.GetInt(Codes.HintCode);
        hintsText.text = Eternals.Hints.ToString();
        coinsText.text = Eternals.Coins.ToString();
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

    public void OpenStatsPopup(){
        SavePlayerPrefs();
        totalLevels.text = "Total Levels Completed = <color=orange>" + Eternals.TotalLevels;
        totalStars.text = "Toatl Stars Earned = <color=orange>" + Eternals.TotalStars;
        bestTime.text = "Lowest Time for Level = <color=orange>" + Eternals.BestTime + "</color> Sec";
        worstTime.text = "Longest Time for Level = <color=orange>" + Eternals.WorstTime + "</color> Sec";
        totalHints.text = "Toatl Hints Used = <color=orange>" + Eternals.TotalHints;
        totalStars.text = "Toatl Coins Collected = <color=orange>" + Eternals.TotalCoins;
        statsPopup.SetActive(true);
    }

}
