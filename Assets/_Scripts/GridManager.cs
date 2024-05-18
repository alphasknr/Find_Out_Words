using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class GridManager : MonoBehaviour
{
    public LevelHandler levelScript;
    public GridType gridType;
    public GridLayoutGroup gridLayoutGroup;
    public string word;
    public Button hitnBtn;
    public TMP_Text timerText;


    public TMP_Text[] wordGrid;
    public GridData[] grids;
    string font0Letters = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
    string font1Letters = "o\"#$%&'()*+-./:;<hi?@[\\Ø0_`{|}~¡¢x¤ä¦§¨©ª«¬­®¯°±²³0µ¶·¸¹º»¼X¾¿";
    string font2Letters = "oÁÂÃÄÅÆÇĆÉĈËÌÍÎÏÐhiÓÔÕĔØ0ÚÛÜÝěĜĝĞxĠäåæçèéêëì®îïðñò0ôõö÷øùķ¼Xýä";
    string font3Letters = "oÿĀāĂăĄąĆćĈĉÌÍČčĎhiđÔēĔĕ0ėĘęĚěĜĝĞxĠġĢģĤĥĦħĨĩĪīĬĭĮį0ıĲĳĴĵĶķĸXĺź";

    List<int> hintList = new List<int>();
    
    int tmpIndex, loopCount, totalWords;
    string tmpWord;
    bool timerActive = false;
    float startTime;


    private void OnEnable() {

        SetGrid();
    }

    private void Start() {
        hitnBtn.onClick.AddListener(OnHintClicked);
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

    void SetGrid(){
        // for(int i = 0; i < font0Letters.Length; i++){Debug.Log(i + "  -   " + font0Letters[i] + "   " + font1Letters[i] + "   " + font2Letters[i] + "   " + font3Letters[i]);}
        ClearData();

        int gridIndex = word.Length-1;
        int charCount = grids[gridIndex].CharCount;
        int columns = grids[gridIndex].Columns;
        int rows = grids[gridIndex].Rows;
        totalWords = columns * rows;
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
            // if(wordGrid[i].text != word){ Debug.Log("False");}
            wordGrid[i].gameObject.SetActive(true);
        }

        int rightIndex = Random.Range(0, totalWords);
        tmpIndex = rightIndex;
        wordGrid[rightIndex].text = word;
        tmpWord = wordGrid[rightIndex].gameObject.name;
        wordGrid[rightIndex].gameObject.name = wordGrid[rightIndex].text;
        timerActive = true;
        startTime = Time.time;
    }

    void OnWordClick(){
        GameObject wObj = EventSystem.current.currentSelectedGameObject;
        if(wObj.name == word){
            Debug.Log("Correct Answer");
            timerActive = false;
            wObj.GetComponent<TextMeshProUGUI>().color = Color.green;
        }
        else
        {
            Debug.Log("Wrong Answer");
            wObj.GetComponent<Button>().interactable = false;
            wObj.GetComponent<TextMeshProUGUI>().color = Color.red;
            hintList.Add(333);
        }
    }

    void OnHintClicked(){
        if(hintList.Count > totalWords - 3){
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

    void ClearData(){
        for (int i = 0; i < wordGrid.Length; i++)
        {
            wordGrid[i].GetComponent<Button>().interactable = true;
            wordGrid[i].gameObject.GetComponent<TextMeshProUGUI>().color = Color.white;
            wordGrid[i].gameObject.SetActive(false);
        }
        hintList.Clear();
    }
}

[System.Serializable]
public class GridData 
{
    public int CharCount, Columns, Rows, FontSize, Xspace, Yspace, Xsize, Ysize;
}

public enum GridType
{
    g1, g2, g3, g4, g5, g6, g7, g8, g9, g10, g11, g12
}