using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class GridManager : MonoBehaviour
{
    public GridType gridType;
    public GridLayoutGroup gridLayoutGroup;
    public string word;
    string font0Letters = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
    string font1Letters = "!\"#$%&'()*+-./:;<=>?@[\\]^_`{|}~¡¢£¤¥¦§¨©ª«¬­®¯°±²³´µ¶·¸¹º»¼½¾¿";
    string font2Letters = "ÀÁÂÃÄÅÆÇÈÉÊËÌÍÎÏÐÑÒÓÔÕÖØÙÚÛÜÝÞßàáâãäåæçèéêëìíîïðñòóôõö÷øùúûüýä";
    string font3Letters = "þÿĀāĂăĄąĆćĈĉĊċČčĎďĐđĒēĔĕĖėĘęĚěĜĝĞğĠġĢģĤĥĦħĨĩĪīĬĭĮįİıĲĳĴĵĶķĸĹĺź";


    public TMP_Text[] wordGrid;
    public GridData[] grids;
    int tmpIndex;
    string tmpWord;

    private void OnEnable() {

        SetGrid();
    }

    void SetGrid(){
        
        // for(int i = 0; i < font0Letters.Length; i++){
        //     Debug.Log(i + "  -   " + font0Letters[i] + "   " + font1Letters[i] + "   " + font2Letters[i] + "   " + font3Letters[i]);
        // }

        // int gridIndex = (int)gridType;
        int gridIndex = word.Length-1;
        int charCount = grids[gridIndex].CharCount;
        int columns = grids[gridIndex].Columns;
        int rows = grids[gridIndex].Rows;
        int totalWords = columns * rows;
        int fontSize = grids[gridIndex].FontSize;
        gridLayoutGroup.constraintCount = columns;
        gridLayoutGroup.spacing = new Vector2(grids[gridIndex].Xspace,grids[gridIndex].Yspace);
        gridLayoutGroup.cellSize = new Vector2(grids[gridIndex].Xsize,grids[gridIndex].Ysize);


        for(int i = 0; i < totalWords; i++){
            // wordGrid[i].text = "WROD";
            string tmpWrongWord = "";
            wordGrid[i].text = word;
            wordGrid[i].fontSize = fontSize;
            wordGrid[i].GetComponent<Button>().onClick.RemoveAllListeners();
            wordGrid[i].GetComponent<Button>().onClick.AddListener(OnWordClick);

            int random = UnityEngine.Random.Range(0, 5);
            if(random == 3){
                for (int k = 0; k < font0Letters.Length; k++)
                {
                    if (word[0] == font0Letters[k])
                    {
                        int randomFont = UnityEngine.Random.Range(1, 4);
                        if (randomFont == 1) { tmpWrongWord += font1Letters[k]; }
                        else if (randomFont == 2) { tmpWrongWord += font2Letters[k]; }
                        else if (randomFont == 3) { tmpWrongWord += font3Letters[k]; }
                    }
                }
            }
            else{
                tmpWrongWord += word[0];
            }

            for(int j = 1; j < word.Length-1; j++){
                for(int k = 0; k < font0Letters.Length; k++){
                    if(word[j] == font0Letters[k]){
                        int randomFont = UnityEngine.Random.Range(1,4);
                        if(randomFont == 1){tmpWrongWord += font1Letters[k];}
                        else if(randomFont == 2){tmpWrongWord += font2Letters[k];}
                        else if(randomFont == 3){tmpWrongWord += font3Letters[k];}
                    }
                }
            }

            random = UnityEngine.Random.Range(0, 5);
            if (random == 3 && word.Length > 1)
            {
                for (int k = 0; k < font0Letters.Length; k++)
                {
                    if (word[word.Length-1] == font0Letters[k])
                    {
                        int randomFont = UnityEngine.Random.Range(1, 4);
                        if (randomFont == 1) { tmpWrongWord += font1Letters[k]; }
                        else if (randomFont == 2) { tmpWrongWord += font2Letters[k]; }
                        else if (randomFont == 3) { tmpWrongWord += font3Letters[k]; }
                    }
                }
            }
            else if(word.Length > 1)
            {
                tmpWrongWord += word[word.Length - 1];
            }

            wordGrid[i].text = tmpWrongWord;

            wordGrid[i].gameObject.SetActive(true);
        }

        int rightIndex = Random.Range(0, totalWords);
        tmpIndex = rightIndex;
        wordGrid[rightIndex].text = word;
        tmpWord = wordGrid[rightIndex].gameObject.name;
        wordGrid[rightIndex].gameObject.name = wordGrid[rightIndex].text;
    }

    void OnWordClick(){
        GameObject wObj = EventSystem.current.currentSelectedGameObject;
        if(wObj.name == word){
            Debug.Log("Correct Answer");
            wObj.GetComponent<TextMeshProUGUI>().color = Color.green;
        }
        else
        {
            Debug.Log("Wrong Answer");
            wObj.GetComponent<Button>().interactable = false;
            wObj.GetComponent<TextMeshProUGUI>().color = Color.red;
        }
    }

    private void OnDisable() {
        if(wordGrid[tmpIndex].gameObject == null){return;}
        wordGrid[tmpIndex].gameObject.name = tmpWord;
        for (int i = 0; i < wordGrid.Length; i++)
        {
            wordGrid[i].GetComponent<Button>().interactable = true;
            wordGrid[i].gameObject.GetComponent<TextMeshProUGUI>().color = Color.white;
            wordGrid[i].gameObject.SetActive(false);
        }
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