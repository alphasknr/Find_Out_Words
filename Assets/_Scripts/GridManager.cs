using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using System.Collections;

public class GridManager : MonoBehaviour
{
    public LevelHandler levelScript;
    public Audiomanager audioScript;
    public GridType gridType;
    public GridLayoutGroup gridLayoutGroup;
    public string word;
    public Button hitnBtn, backYesBtn, optionsWinBtn, optionsFailBtn, retryWinBtn, retryFailBtn, levelBtn, nextBtn;
    public TMP_Text timerText, wordText;

    public TMP_Text[] wordGrid;
    public GridData[] grids;
    string font0Letters = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
    string font1Letters = "o\"#$%&'()*+-./:;<hi?@[\\Ø0_`{|}~¡¢x¤ä¦§¨©ª«¬-®¯°±²³0µ¶·¸¹º»¼X¾¿";
    string font2Letters = "oÁÂÃÄÅÆÇĆÉĈËÌÍÎÏÐhiÓÔÕĔØ0ÚÛÜÝěĜĝĞxĠäåæçèéêëì®îïðñò0ôõö÷øùķ¼Xýä";
    string font3Letters = "oÿĀāĂăĄąĆćĈĉÌÍČčĎhiđÔēĔĕ0ėĘęĚěĜĝĞxĠġĢģĤĥĦħĨĩĪīĬĭĮį0ıĲĳĴĵĶķĸXĺź";

    List<int> hintList = new List<int>();
    
    int tmpIndex, totalWords, lives = 1, wrongCount, starCount;
    string tmpWord;
    bool timerActive = false;
    float startTime, duration;


    private void OnEnable() {

        //SetGrid();
    }

    private void Start() {
        hitnBtn.onClick.AddListener(OnHintClicked);
        backYesBtn.onClick.AddListener(OnBackYesClicked);
        optionsWinBtn.onClick.AddListener(delegate{FlowManager.Instance.optionsPopup.SetActive(true);});
        optionsFailBtn.onClick.AddListener(delegate{FlowManager.Instance.optionsPopup.SetActive(true);});
        retryWinBtn.onClick.AddListener(SetGrid);
        retryFailBtn.onClick.AddListener(SetGrid);
        levelBtn.onClick.AddListener(OnBackYesClicked);
        nextBtn.onClick.AddListener(OnNextClicked);
    }

    private void Update() {
        if (timerActive)
        {
            float t = Time.time - startTime;

            string minutes = ((int)t / 60).ToString("00");
            string seconds = (t % 60).ToString("00");

            timerText.text = minutes + ":" + seconds;
        }
    }

    public void SetGrid(){
        // for(int i = 0; i < font0Letters.Length; i++){Debug.Log(i + "  -   " + font0Letters[i] + "   " + font1Letters[i] + "   " + font2Letters[i] + "   " + font3Letters[i]);}
        ClearData();

        wordText.text = word;
        int gridIndex = word.Length-1;
        int charCount = grids[gridIndex].CharCount;
        int columns = grids[gridIndex].Columns;
        int rows = grids[gridIndex].Rows;
        totalWords = columns * rows;
        duration = grids[gridIndex].duration;
        int fontSize = grids[gridIndex].FontSize;
        gridLayoutGroup.constraintCount = columns;
        gridLayoutGroup.spacing = new Vector2(grids[gridIndex].Xspace,grids[gridIndex].Yspace);
        gridLayoutGroup.cellSize = new Vector2(grids[gridIndex].Xsize,grids[gridIndex].Ysize);

        for(int i = 0; i < totalWords; i++){
            string tmpWrongWord = "";
            string ranWord = "";
            wordGrid[i].text = word;
            wordGrid[i].fontSize = fontSize;
            wordGrid[i].GetComponent<Button>().onClick.RemoveAllListeners();
            wordGrid[i].GetComponent<Button>().onClick.AddListener(OnWordClick);

            int ran = UnityEngine.Random.Range(0, word.Length);
            for (int k = 0; k < font0Letters.Length; k++)
            {
                if (word[ran] == font0Letters[k])
                {
                    int randomFont = UnityEngine.Random.Range(1, 4);
                    if (randomFont == 1) { tmpWrongWord += font1Letters[k]; }
                    else if (randomFont == 2) { tmpWrongWord += font2Letters[k]; }
                    else if (randomFont == 3) { tmpWrongWord += font3Letters[k]; }
                    break;
                }
            }

            for (int k = 0; k < word.Length; k++)
            {
                if (k == ran)
                {
                    ranWord += tmpWrongWord;
                }
                else
                {
                    ranWord += word[k];
                }
            }

            wordGrid[tmpIndex].gameObject.name = "Word (" + i +")";
            wordGrid[i].text = tmpWrongWord;
            wordGrid[i].text = ranWord;
            wordGrid[i].gameObject.SetActive(true);
        }

        int rightIndex = Random.Range(0, totalWords);
        tmpIndex = rightIndex;
        wordGrid[rightIndex].text = word;
        tmpWord = wordGrid[rightIndex].gameObject.name;
        wordGrid[rightIndex].gameObject.name = wordGrid[rightIndex].text;
        FlowManager.Instance.levelScreen.SetActive(false);
        FlowManager.Instance.hintCoverBtn.gameObject.SetActive(false);
        FlowManager.Instance.gameScreen.SetActive(true);
        FlowManager.Instance.livesBox.SetActive(true);
        timerActive = true;
        startTime = Time.time;
        FindAnyObjectByType<Admobads>().ShowBanner();
        FindAnyObjectByType<Admobads>().ShowInterstitialAd();
    }

    void OnWordClick(){
        GameObject wObj = EventSystem.current.currentSelectedGameObject;
        if(wObj.name == word){
            Debug.Log("Correct Answer");
            audioScript.CorrectSound();
            timerActive = false;
            wObj.GetComponent<TextMeshProUGUI>().color = Color.green;
            float finishedTime = Time.time - startTime;
            if(finishedTime <= 20){
                starCount = 3;
                FlowManager.Instance.winText.text = "Great! \n You got All 3 Stars";
            }
            else if(finishedTime <= 40){
                starCount = 2;
                FlowManager.Instance.winText.text = "Finish in 20 Sec for 3 Stars";
            }
            else{
                starCount = 1;
                FlowManager.Instance.winText.text = "Finish in 40 Sec for 2 Stars";
            }
            FlowManager.Instance.winStarImage.sprite = FlowManager.Instance.starSprites[starCount];
            Eternals.TotalStars += starCount;
            Eternals.TotalLevels += 1;
            FindAnyObjectByType<PlayGamesManager>().GPGSCheckAchievements();
            if(Eternals.BestTime == 0 || Eternals.BestTime > finishedTime){Eternals.BestTime = (int)finishedTime;}
            if(Eternals.WorstTime == 0 || Eternals.WorstTime < finishedTime){Eternals.WorstTime = (int)finishedTime;}
            FlowManager.Instance.SavePlayerPrefs();
            StartCoroutine(WinScreen());
        }
        else
        {
            Debug.Log("Wrong Answer");
            audioScript.WrongSound();
            lives--;
            FlowManager.Instance.livesText.text = lives + "/1";
            if(lives == 0){
                audioScript.FailSound();
                FlowManager.Instance.failPopup.SetActive(true);
            }
            wObj.GetComponent<Button>().interactable = false;
            wObj.GetComponent<TextMeshProUGUI>().color = Color.red;
            hintList.Add(333);
        }
    }
    void OnNextClicked()
    {
        FindAnyObjectByType<Admobads>().HideBanner();
        FindAnyObjectByType<Admobads>().ShowInterstitialAd();
        levelScript.SaveLevel(starCount);
    }

    IEnumerator WinScreen(){
        FlowManager.Instance.blocker.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        audioScript.WinSound();
        FlowManager.Instance.blocker.SetActive(false);
        FlowManager.Instance.winPopup.SetActive(true);
    }

    void OnHintClicked(){
        if(Eternals.Hints < 1){
            FlowManager.Instance.shopPopup.SetActive(true);
            return;
        }
        if(hintList.Count > totalWords - 3){
            
            FlowManager.Instance.warningText.text = "No need to use the hints, you can finish the game easily.";
            FlowManager.Instance.warningPopup.SetActive(true);
            StopCoroutine(CloseWarning());
            StartCoroutine(CloseWarning());
            return;
        }
        int rand = UnityEngine.Random.Range(0, totalWords);
        while(wordGrid[rand].gameObject.name == word || hintList.Contains(rand) || wordGrid[rand].color == Color.red ){
            rand = UnityEngine.Random.Range(0, totalWords);
        }
        hintList.Add(rand);
        wordGrid[rand].color = Color.black;
        wordGrid[rand].GetComponent<Button>().interactable = false;
    }

    IEnumerator CloseWarning(){
        yield return new WaitForSeconds(1.5f);
        FlowManager.Instance.warningPopup.SetActive(false);
    }

    void OnBackYesClicked(){
        FindAnyObjectByType<Admobads>().HideBanner();
        FindAnyObjectByType<Admobads>().ShowInterstitialAd();
        StartCoroutine(BacktoLevels());
    }

    IEnumerator BacktoLevels(){
        FlowManager.Instance.loadingScreen.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        ClearData();
        FlowManager.Instance.gameScreen.SetActive(false);
        FlowManager.Instance.hintCoverBtn.gameObject.SetActive(true);
        FlowManager.Instance.levelScreen.SetActive(true);
        FlowManager.Instance.loadingScreen.SetActive(false);
        FlowManager.Instance.livesBox.SetActive(false);
    }

    void ClearData(){
        for (int i = 0; i < wordGrid.Length; i++)
        {
            wordGrid[i].GetComponent<Button>().interactable = true;
            wordGrid[i].gameObject.GetComponent<TextMeshProUGUI>().color = Color.white;
            wordGrid[i].gameObject.SetActive(false);
        }
        // FlowManager.Instance.winPopup.SetActive(false);
        // FlowManager.Instance.failPopup.SetActive(false);
        hintList.Clear();
        lives = 1;
        FlowManager.Instance.livesText.text = lives + "/1";
    }
}

[System.Serializable]
public class GridData 
{
    public int CharCount, Columns, Rows, FontSize, Xspace, Yspace, Xsize, Ysize, duration;
}

public enum GridType
{
    g1, g2, g3, g4, g5, g6, g7, g8, g9, g10, g11, g12
}