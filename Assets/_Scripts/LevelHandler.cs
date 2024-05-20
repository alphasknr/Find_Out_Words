
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using System;
using System.Collections;
using UnityEngine.UI;
using TMPro;
using UnityEditor.Timeline;

public class LevelHandler : MonoBehaviour
{
    public GridManager gridScript;
    public TextAsset wordsTextAsset, numTextAsset, letTextAsset, fruitTextAsset, vegTextAsset;
    public Button wordBtn, letterBtn, numBtn, fruitBtn, vegBtn, lbackBtn, playBtn, gBackBtn;
    public GameObject levelPrefab, prefabParent;
    public TMP_Text levelTitle;
    List<int> wordL = new List<int>(); List<string> wordW = new List<string>(); List<int> wordS = new List<int>(); List<int> wordT = new List<int>();
    List<int> numL = new List<int>(); List<int> numN = new List<int>(); List<int> numS = new List<int>(); List<int> numW = new List<int>();
    List<int> letL = new List<int>(); List<string> letC = new List<string>(); List<int> letS = new List<int>(); List<int> letW = new List<int>();
    List<int> fruL = new List<int>(); List<string> fruN = new List<string>(); List<int> fruS = new List<int>(); List<int> fruW = new List<int>();
    List<int> vegL = new List<int>(); List<string> vegN = new List<string>(); List<int> vegS = new List<int>(); List<int> vegW = new List<int>();

    List<WordLevel> wordLevels = new List<WordLevel>();
    List<NumLevel> numLevels = new List<NumLevel>();
    List<LetLevel> letLevels = new List<LetLevel>();    
    List<FruitLevel> fruitLevels = new List<FruitLevel>();
    List<VegLevel> vegLevels = new List<VegLevel>();

    List<GameObject> tempLevels = new List<GameObject>();

    private void OnEnable() {
        // Debug.Log(text);
        // GenerateWordLevels();
        // GenerateNumberLevels();
        // GenerateLetterLevels();
        // GenerateFruitLevels();
        // GenerateVegLevels();
    }

    private void Start() {
        wordBtn.onClick.AddListener(delegate {StopAllCoroutines(); StartCoroutine(GenerateWordLevels()); });
        letterBtn.onClick.AddListener(delegate { StopAllCoroutines(); StartCoroutine(GenerateLetterLevels()); });
        numBtn.onClick.AddListener(delegate { StopAllCoroutines(); StartCoroutine(GenerateNumberLevels()); });
        fruitBtn.onClick.AddListener(delegate { StopAllCoroutines(); StartCoroutine(GenerateFruitLevels()); });
        vegBtn.onClick.AddListener(delegate { StopAllCoroutines(); StartCoroutine(GenerateVegLevels()); });

        lbackBtn.onClick.AddListener(OnBackBtnClicked);
        gBackBtn.onClick.AddListener(OnGBackClicked);
        playBtn.onClick.AddListener(OnPlayClicked);
    }

    void OnPlayClicked(){
        FlowManager.Instance.menuBtns.SetActive(false);
        FlowManager.Instance.genreBtns.SetActive(true);
    }

    void OnGBackClicked(){
        FlowManager.Instance.genreBtns.SetActive(false);
        FlowManager.Instance.menuBtns.SetActive(true);
    }

    void OnBackBtnClicked(){
        FlowManager.Instance.menuScreen.SetActive(true);
        FlowManager.Instance.levelScreen.SetActive(false);
    }

    IEnumerator OnGenreClicked(){
        FlowManager.Instance.loadingScreen.SetActive(true);
        yield return new WaitForSeconds(3f);
        FlowManager.Instance.menuScreen.SetActive(false);
        FlowManager.Instance.levelScreen.SetActive(true);
        FlowManager.Instance.loadingScreen.SetActive(false);
        FlowManager.Instance.livesBox.SetActive(true);
    }

    public void OnLevelClicked(){
        string word = EventSystem.current.currentSelectedGameObject.name;
        Debug.Log(word.Split('-')[0]);
        gridScript.word = word.Split('-')[0];
        gridScript.SetGrid();
    }

    IEnumerator GenerateWordLevels(){
        DeletePreviousLevels();
        StartCoroutine(OnGenreClicked());
        string jsonString = wordsTextAsset.text;
        WordJson JsonData = JsonUtility.FromJson<WordJson>(jsonString);
        foreach (var item in JsonData.WordsData) { wordL.Add(item.L); wordW.Add(item.W); wordS.Add(item.S); wordT.Add(item.T); }
        levelTitle.text = "words";
        for (int i = 0; i < wordL.Count; i++)
        {
            GameObject lGo = Instantiate(levelPrefab, prefabParent.transform);
            lGo.name = wordL[i].ToString();
            lGo.GetComponent<Level>().levelBg.gameObject.name = wordW[i] + "-" + i;
            lGo.GetComponent<Level>().lvlNumber.text = wordL[i].ToString();
            lGo.GetComponent<Level>().lvlName.text = wordW[i];
            lGo.GetComponent<Level>().levelStars.sprite = FlowManager.Instance.starSprites[wordT[i]];
            if(wordS[i] == 1){lGo.GetComponent<Level>().cover.SetActive(false);}
            tempLevels.Add(lGo);
            if (i % 10 == 0) { yield return new WaitForSeconds(0.01f); } // Adjust this number based on performance
        }
    }

    IEnumerator GenerateNumberLevels(){
        DeletePreviousLevels();
        StartCoroutine(OnGenreClicked());
        string jsonString = numTextAsset.text;
        NumJson JsonData = JsonUtility.FromJson<NumJson>(jsonString);
        foreach (var item in JsonData.NumbersData) { numL.Add(item.L); numN.Add(item.N); numS.Add(item.S); numW.Add(item.W); }

        for (int i = 0; i < numL.Count; i++)
        {
            GameObject lGo = Instantiate(levelPrefab, prefabParent.transform);
            lGo.GetComponent<Level>().levelBg.gameObject.name = numN[i] + "-" + i;
            lGo.name = numL[i].ToString();
            lGo.GetComponent<Level>().lvlNumber.text = numL[i].ToString();
            lGo.GetComponent<Level>().lvlName.text = numN[i].ToString();
            lGo.GetComponent<Level>().levelStars.sprite = FlowManager.Instance.starSprites[numW[i]];
            if (numS[i] == 1) { lGo.GetComponent<Level>().cover.SetActive(false); }
            tempLevels.Add(lGo);
            if (i % 10 == 0) { yield return new WaitForSeconds(0.01f); } // Adjust this number based on performance
        }
        levelTitle.text = "Numbers";
    }

    IEnumerator GenerateLetterLevels(){
        DeletePreviousLevels();
        StartCoroutine(OnGenreClicked());
        string jsonString = letTextAsset.text;
        LetJson JsonData = JsonUtility.FromJson<LetJson>(jsonString);
        foreach (var item in JsonData.LettersData) { letL.Add(item.L); letC.Add(item.C); letS.Add(item.S); letW.Add(item.W); }

        for (int i = 0; i < letL.Count; i++)
        {
            GameObject lGo = Instantiate(levelPrefab, prefabParent.transform);
            lGo.GetComponent<Level>().levelBg.gameObject.name = letC[i] + "-" + i;
            lGo.name = letL[i].ToString();
            lGo.GetComponent<Level>().lvlNumber.text = letL[i].ToString();
            lGo.GetComponent<Level>().lvlName.text = letC[i].ToString();
            lGo.GetComponent<Level>().levelStars.sprite = FlowManager.Instance.starSprites[letW[i]];
            if (letS[i] == 1) { lGo.GetComponent<Level>().cover.SetActive(false); }
            tempLevels.Add(lGo);
            if (i % 10 == 0) { yield return new WaitForSeconds(0.01f); } // Adjust this number based on performance
        }
        levelTitle.text = "Letters";
    }

    IEnumerator GenerateFruitLevels(){
        DeletePreviousLevels();
        StartCoroutine(OnGenreClicked());
        string jsonString = fruitTextAsset.text;
        FruitJson JsonData = JsonUtility.FromJson<FruitJson>(jsonString);
        foreach (var item in JsonData.FruitsData) { fruL.Add(item.L); fruN.Add(item.N); fruS.Add(item.S); fruW.Add(item.W); }

        for (int i = 0; i < fruL.Count; i++)
        {
            GameObject lGo = Instantiate(levelPrefab, prefabParent.transform);
            lGo.GetComponent<Level>().levelBg.gameObject.name = fruN[i] + "-" + i;
            lGo.name = fruL[i].ToString();
            lGo.GetComponent<Level>().lvlNumber.text = fruL[i].ToString();
            lGo.GetComponent<Level>().lvlName.text = fruN[i].ToString();
            lGo.GetComponent<Level>().levelStars.sprite = FlowManager.Instance.starSprites[fruW[i]];
            if (fruS[i] == 1) { lGo.GetComponent<Level>().cover.SetActive(false); }
            tempLevels.Add(lGo);
            if (i % 10 == 0) { yield return new WaitForSeconds(0.01f); } // Adjust this number based on performance
        }
        levelTitle.text = "Fruits";
    }

    IEnumerator GenerateVegLevels(){
        DeletePreviousLevels();
        StartCoroutine(OnGenreClicked());
        string jsonString = vegTextAsset.text;
        VegJson JsonData = JsonUtility.FromJson<VegJson>(jsonString);
        foreach (var item in JsonData.VegData) { vegL.Add(item.L); vegN.Add(item.N); vegS.Add(item.S); vegW.Add(item.W); }

        for (int i = 0; i < vegL.Count; i++)
        {
            GameObject lGo = Instantiate(levelPrefab, prefabParent.transform);
            lGo.GetComponent<Level>().levelBg.gameObject.name = vegN[i] + "-" + i;
            lGo.name = vegL[i].ToString();
            lGo.GetComponent<Level>().lvlNumber.text = vegL[i].ToString();
            lGo.GetComponent<Level>().lvlName.text = vegN[i].ToString();
            lGo.GetComponent<Level>().levelStars.sprite = FlowManager.Instance.starSprites[vegW[i]];
            if (vegS[i] == 1) { lGo.GetComponent<Level>().cover.SetActive(false); }
            tempLevels.Add(lGo);
            if (i % 10 == 0) { yield return new WaitForSeconds(0.01f); } // Adjust this number based on performance
        }
        levelTitle.text = "Vegetables";
    }

    void DeletePreviousLevels(){
        for(int i = 0; i < tempLevels.Count; i++){
            Destroy(tempLevels[i]);
        }
    }

}
[Serializable] public class WordJson { public List<WordLevel> WordsData = new List<WordLevel>(); }
[Serializable] public class WordLevel { public int L, S, T; public string W; }

[Serializable] public class NumJson { public List<NumLevel> NumbersData = new List<NumLevel>(); }
[Serializable] public class NumLevel { public int L, N, S, W; }

[Serializable] public class LetJson { public List<LetLevel> LettersData = new List<LetLevel>(); }
[Serializable] public class LetLevel { public int L, S, W; public string C;}

[Serializable] public class FruitJson { public List<FruitLevel> FruitsData = new List<FruitLevel>(); }
[Serializable] public class FruitLevel { public int L, S, W; public string N; }

[Serializable] public class VegJson { public List<VegLevel> VegData = new List<VegLevel>();}
[Serializable] public class VegLevel { public int L, S, W; public string N;}