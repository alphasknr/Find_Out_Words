using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using System;
using System.Collections;
using UnityEngine.UI;
using TMPro;

public class LevelHandler : MonoBehaviour
{
    public GridManager gridScript;
    public TextAsset wordsTextAsset, numTextAsset, letTextAsset, fruitTextAsset, vegTextAsset;
    public Button wordBtn, letterBtn, numBtn, fruitBtn, vegBtn, lbackBtn, playBtn, gBackBtn;
    public GameObject levelPrefab, prefabParent;
    public TMP_Text levelTitle;
    public Scrollbar scrollBar;
    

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

    int levelIndex, genreIndex, maxLevelIndex;
    bool isLevelsLoaded;

    private void OnEnable() {
        //scrollBar.value = scrollValue;
        // SetScrollValue(2000);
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
        DeletePreviousLevels();
        FlowManager.Instance.menuScreen.SetActive(true);
        FlowManager.Instance.levelScreen.SetActive(false);
    }

    IEnumerator OnGenreClicked(){
        FlowManager.Instance.loadingScreen.SetActive(true);
        yield return new WaitUntil(() => isLevelsLoaded);
        // yield return new WaitForSeconds(1f);
        FlowManager.Instance.gameScreen.SetActive(false);
        FlowManager.Instance.menuScreen.SetActive(false);
        FlowManager.Instance.livesBox.SetActive(false);
        FlowManager.Instance.levelScreen.SetActive(true);
        FlowManager.Instance.loadingScreen.SetActive(false);
    }

    public void OnLevelClicked(){
        string word = EventSystem.current.currentSelectedGameObject.name;
        Debug.Log(word.Split('-')[1]);
        gridScript.word = word.Split('-')[0];
        levelIndex = int.Parse(word.Split('-')[1]);
        gridScript.SetGrid();
    }

    IEnumerator SetScrollValue(int pMaxLevels){
        scrollBar.enabled = false;
        float rowValue = 3f / pMaxLevels;
        float rowNumber = (float)maxLevelIndex/3;
        if((maxLevelIndex + 1) % 3 == 0){rowNumber = (maxLevelIndex + 1) / 3;}
        else if((maxLevelIndex + 2) % 3 == 0){rowNumber = (maxLevelIndex + 2) / 3;}
        float scrollValue = 1f -  rowValue * (rowNumber-1);
        // Debug.Log("SV = " + scrollValue + "RV = " + rowValue + " Max Level Index is " + maxLevelIndex);
        scrollValue = Mathf.Clamp(scrollValue, 0f, 1f);
        yield return null;
        scrollBar.value = scrollValue;
        scrollBar.enabled = true;
        Canvas.ForceUpdateCanvases();
        // Debug.Log(scrollBar.value);
    }

    IEnumerator GenerateWordLevels(){
        StartCoroutine(OnGenreClicked());
        DeletePreviousLevels();
        genreIndex = 1;
        string jsonString = LevelDataString();
        WordJson JsonData = JsonUtility.FromJson<WordJson>(jsonString);
        foreach (var item in JsonData.WordsData) { wordL.Add(item.L); wordW.Add(item.W); wordS.Add(item.S); wordT.Add(item.T); }
        // Debug.Log(wordL.Count);
        for (int i = 0; i < wordL.Count; i++)
        {
            // Debug.Log("Inside Loop");
            GameObject lGo = Instantiate(levelPrefab, prefabParent.transform);
            lGo.name = wordL[i].ToString();
            lGo.GetComponent<Level>().levelBg.gameObject.name = wordW[i] + "-" + i;
            lGo.GetComponent<Level>().levelBg.sprite = FlowManager.Instance.levelBgSprite;
            lGo.GetComponent<Level>().lvlNumber.text = wordL[i].ToString();
            lGo.GetComponent<Level>().lvlName.text = wordW[i].ToString();
            lGo.GetComponent<Level>().levelStars.sprite = FlowManager.Instance.starSprites[wordT[i]];
            if(wordS[i] == 1){lGo.GetComponent<Level>().cover.SetActive(false); maxLevelIndex++;}
            tempLevels.Add(lGo);
            if (i % 50 == 0) { yield return new WaitForSeconds(0.01f); } // Adjust this number based on performance
        }
        levelTitle.text = "words";
        StartCoroutine(SetScrollValue(wordL.Count));
        isLevelsLoaded = true;
    }

    IEnumerator GenerateNumberLevels(){
        StartCoroutine(OnGenreClicked());
        DeletePreviousLevels();
        genreIndex = 2;
        string jsonString = LevelDataString();
        NumJson JsonData = JsonUtility.FromJson<NumJson>(jsonString);
        foreach (var item in JsonData.NumbersData) { numL.Add(item.L); numN.Add(item.N); numS.Add(item.S); numW.Add(item.W); }

        for (int i = 0; i < numL.Count; i++)
        {
            GameObject lGo = Instantiate(levelPrefab, prefabParent.transform);
            lGo.name = numL[i].ToString();
            lGo.GetComponent<Level>().levelBg.gameObject.name = numN[i] + "-" + i;
            lGo.GetComponent<Level>().levelBg.sprite = FlowManager.Instance.levelBgSprite;
            lGo.GetComponent<Level>().lvlNumber.text = numL[i].ToString();
            lGo.GetComponent<Level>().lvlName.text = numN[i].ToString();
            lGo.GetComponent<Level>().levelStars.sprite = FlowManager.Instance.starSprites[numW[i]];
            if (numS[i] == 1) { lGo.GetComponent<Level>().cover.SetActive(false); maxLevelIndex++; }
            tempLevels.Add(lGo);
            if (i % 50 == 0) { yield return new WaitForSeconds(0.01f); } // Adjust this number based on performance
        }
        levelTitle.text = "Numbers";
        StartCoroutine(SetScrollValue(numL.Count));
        isLevelsLoaded = true;
    }

    IEnumerator GenerateLetterLevels(){
        StartCoroutine(OnGenreClicked());
        DeletePreviousLevels();
        genreIndex = 3;
        string jsonString = LevelDataString();
        LetJson JsonData = JsonUtility.FromJson<LetJson>(jsonString);
        foreach (var item in JsonData.LettersData) { letL.Add(item.L); letC.Add(item.C); letS.Add(item.S); letW.Add(item.W); }

        for (int i = 0; i < letL.Count; i++)
        {
            GameObject lGo = Instantiate(levelPrefab, prefabParent.transform);
            lGo.GetComponent<Level>().levelBg.gameObject.name = letC[i] + "-" + i;
            lGo.name = letL[i].ToString();
            lGo.GetComponent<Level>().levelBg.sprite = FlowManager.Instance.levelBgSprite;
            lGo.GetComponent<Level>().lvlNumber.text = letL[i].ToString();
            lGo.GetComponent<Level>().lvlName.text = letC[i].ToString();
            lGo.GetComponent<Level>().levelStars.sprite = FlowManager.Instance.starSprites[letW[i]];
            if (letS[i] == 1) { lGo.GetComponent<Level>().cover.SetActive(false); maxLevelIndex++;}
            tempLevels.Add(lGo);
            if (i % 50 == 0) { yield return new WaitForSeconds(0.01f); } // Adjust this number based on performance
        }
        levelTitle.text = "Letters";
        StartCoroutine(SetScrollValue(letL.Count));
        isLevelsLoaded = true;
    }

    IEnumerator GenerateFruitLevels(){
        DeletePreviousLevels();
        StartCoroutine(OnGenreClicked());
        genreIndex = 4;
        string jsonString = LevelDataString();
        FruitJson JsonData = JsonUtility.FromJson<FruitJson>(jsonString);
        foreach (var item in JsonData.FruitsData) { fruL.Add(item.L); fruN.Add(item.N); fruS.Add(item.S); fruW.Add(item.W); }

        for (int i = 0; i < fruL.Count; i++)
        {
            GameObject lGo = Instantiate(levelPrefab, prefabParent.transform);
            lGo.GetComponent<Level>().levelBg.gameObject.name = fruN[i] + "-" + i;
            lGo.name = fruL[i].ToString();
            lGo.GetComponent<Level>().levelBg.sprite = FlowManager.Instance.levelBgSprite;
            lGo.GetComponent<Level>().lvlNumber.text = fruL[i].ToString();
            lGo.GetComponent<Level>().lvlName.text = fruN[i].ToString();
            lGo.GetComponent<Level>().levelStars.sprite = FlowManager.Instance.starSprites[fruW[i]];
            if (fruS[i] == 1) { lGo.GetComponent<Level>().cover.SetActive(false); maxLevelIndex++; }
            tempLevels.Add(lGo);
            if (i % 50 == 0) { yield return new WaitForSeconds(0.01f); } // Adjust this number based on performance
        }
        levelTitle.text = "Fruits";
        StartCoroutine(SetScrollValue(fruL.Count));
        isLevelsLoaded = true;
    }

    IEnumerator GenerateVegLevels(){
        DeletePreviousLevels();
        StartCoroutine(OnGenreClicked());
        genreIndex = 5;
        string jsonString = LevelDataString();
        VegJson JsonData = JsonUtility.FromJson<VegJson>(jsonString);
        foreach (var item in JsonData.VegData) { vegL.Add(item.L); vegN.Add(item.N); vegS.Add(item.S); vegW.Add(item.W); }

        for (int i = 0; i < vegL.Count; i++)
        {
            GameObject lGo = Instantiate(levelPrefab, prefabParent.transform);
            lGo.GetComponent<Level>().levelBg.gameObject.name = vegN[i] + "-" + i;
            lGo.name = vegL[i].ToString();
            lGo.GetComponent<Level>().levelBg.sprite = FlowManager.Instance.levelBgSprite;
            lGo.GetComponent<Level>().lvlNumber.text = vegL[i].ToString();
            lGo.GetComponent<Level>().lvlName.text = vegN[i].ToString();
            lGo.GetComponent<Level>().levelStars.sprite = FlowManager.Instance.starSprites[vegW[i]];
            if (vegS[i] == 1) { lGo.GetComponent<Level>().cover.SetActive(false); maxLevelIndex = i; }
            tempLevels.Add(lGo);
            if (i % 50 == 0) { yield return new WaitForSeconds(0.01f); } // Adjust this number based on performance
        }
        levelTitle.text = "Vegetables";
        StartCoroutine(SetScrollValue(vegL.Count));
        isLevelsLoaded = true;
    }

    public void SaveLevel(int pStars){
         Debug.Log(wordL.Count + "next 2 and genre index is " + genreIndex);
        if (genreIndex == 1){
            try{wordS[levelIndex+1] = 1;} catch{Debug.Log("Complete");}
            if(wordT[levelIndex] > pStars){pStars = wordT[levelIndex];}
            wordT[levelIndex] = pStars;
            for(int i = 0; i < wordL.Count; i++){
                WordLevel wordLevel = new WordLevel{L = wordL[i],W = wordW[i],S = wordS[i],T = wordT[i]};
                wordLevels.Add(wordLevel);
            }
            WordJson wordJson = new WordJson{WordsData = wordLevels};
            string dataString = JsonUtility.ToJson(wordJson);
            PlayerPrefs.SetString(Codes.WordCode,dataString);
            StartCoroutine(GenerateWordLevels());
        }
        else if (genreIndex == 2){
            try{numS[levelIndex] = 1;} catch{ Debug.Log("Complete"); }
            if(numW[levelIndex] > pStars){pStars = numW[levelIndex];}
            numW[levelIndex] = pStars;
            for (int i = 0; i < numL.Count; i++)
            {
                NumLevel numLevel = new NumLevel{L = numL[i], N = numN[i], S = numS[i], W = numW[i]};
                numLevels.Add(numLevel);
            }
            NumJson numJson = new NumJson { NumbersData = numLevels};
            string dataString = JsonUtility.ToJson(numJson);
            PlayerPrefs.SetString(Codes.WordCode, dataString);
            StartCoroutine(GenerateNumberLevels());
        }
        else if (genreIndex == 3){
            try{letS[levelIndex+1] = 1;} catch{ Debug.Log("Complete"); }
            if(letW[levelIndex] > pStars){pStars = letW[levelIndex];}
            letW[levelIndex] = pStars;
            for(int i = 0; i < letL.Count; i++){
                LetLevel letLevel = new LetLevel{L = letL[i], S = letS[i], C = letC[i], W = letW[i]};
                letLevels.Add(letLevel);
            }
            LetJson letJson = new LetJson { LettersData = letLevels};
            string dataString = JsonUtility.ToJson(letJson);
            PlayerPrefs.SetString(Codes.LetterCode, dataString);
            StartCoroutine(GenerateLetterLevels());
        }
        else if (genreIndex == 4){
            try{fruS[levelIndex+1] = 1;} catch{ Debug.Log("Complete"); }
            if(fruW[levelIndex] > pStars){pStars = fruW[levelIndex];}
            fruW[levelIndex] = pStars;
            for(int i = 0; i < fruL.Count; i++){
                FruitLevel fruitLevel = new FruitLevel{L = fruL[i], S = fruS[i], N = fruN[i], W = fruW[i]};
                fruitLevels.Add(fruitLevel);
            }
            FruitJson fruitJson = new FruitJson { FruitsData = fruitLevels};
            string dataString = JsonUtility.ToJson(fruitJson);
            PlayerPrefs.SetString(Codes.FruitCode, dataString);
            StartCoroutine(GenerateFruitLevels());
        }
        else if (genreIndex == 5){
            try{vegS[levelIndex+1] = 1;} catch{ Debug.Log("Complete"); }
            if(vegW[levelIndex] > pStars){pStars = vegW[levelIndex];}
            vegW[levelIndex] = pStars;
            for(int i = 0; i < vegL.Count; i++){
                VegLevel vegLevel = new VegLevel{L = vegL[i], S = vegS[i], N = vegN[i], W = vegW[i]};
                vegLevels.Add(vegLevel);
            }
            VegJson vegJson = new VegJson {VegData = vegLevels};
            string dataString = JsonUtility.ToJson(vegJson);
            PlayerPrefs.SetString(Codes.VegCode, dataString);
            StartCoroutine(GenerateVegLevels());
        }
        // DeletePreviousLevels();
    }

    public string LevelDataString(){
        string jsonString = "";
        if(genreIndex == 1){
            if(PlayerPrefs.HasKey(Codes.WordCode)){jsonString = PlayerPrefs.GetString(Codes.WordCode); }
            else{jsonString = wordsTextAsset.text;}
        }
        else if(genreIndex == 2){
            if(PlayerPrefs.HasKey(Codes.NumberCode)){jsonString = PlayerPrefs.GetString(Codes.NumberCode); }
            else{jsonString = numTextAsset.text;}
        }
        else if (genreIndex == 3){
            if (PlayerPrefs.HasKey(Codes.LetterCode)) { jsonString = PlayerPrefs.GetString(Codes.LetterCode); }
            else { jsonString = letTextAsset.text; }
        }
        else if (genreIndex == 4){
            if (PlayerPrefs.HasKey(Codes.FruitCode)) { jsonString = PlayerPrefs.GetString(Codes.FruitCode); }
            else { jsonString = fruitTextAsset.text; }
        }
        else if (genreIndex == 5){
            if (PlayerPrefs.HasKey(Codes.VegCode)) { jsonString = PlayerPrefs.GetString(Codes.VegCode); }
            else { jsonString = vegTextAsset.text; }
        }
        return jsonString;
    }

    void DeletePreviousLevels(){
        wordL.Clear(); wordS.Clear(); wordT.Clear(); wordW.Clear(); wordLevels.Clear();
        numL.Clear(); numN.Clear(); numS.Clear(); numW.Clear(); numLevels.Clear();
        letL.Clear(); letS.Clear(); letW.Clear(); letC.Clear(); letLevels.Clear();
        fruL.Clear(); fruS.Clear(); fruW.Clear(); fruN.Clear(); fruitLevels.Clear();
        vegL.Clear(); vegS.Clear(); vegW.Clear(); vegN.Clear(); vegLevels.Clear();
        isLevelsLoaded = false;
        maxLevelIndex = 0;
        for(int i = 0; i < tempLevels.Count; i++){
            Destroy(tempLevels[i]);
        }
    }

}
[Serializable] public class WordJson { public List<WordLevel> WordsData = new List<WordLevel>(); }
[Serializable] public class WordLevel { public int L, S, T; public string W; }
//                                      Level, Status, T=Stars, Word

[Serializable] public class NumJson { public List<NumLevel> NumbersData = new List<NumLevel>(); }
[Serializable] public class NumLevel { public int L, N, S, W; }
//                                      Level, Number, Status, W=Stars

[Serializable] public class LetJson { public List<LetLevel> LettersData = new List<LetLevel>(); }
[Serializable] public class LetLevel { public int L, S, W; public string C;}
//                                      Level, Status, W-Stars, C-LvlName

[Serializable] public class FruitJson { public List<FruitLevel> FruitsData = new List<FruitLevel>(); }
[Serializable] public class FruitLevel { public int L, S, W; public string N; }
//                                      Level, Status, W-Stars, N-LvlName

[Serializable] public class VegJson { public List<VegLevel> VegData = new List<VegLevel>();}
[Serializable] public class VegLevel { public int L, S, W; public string N;}
//                                      Level, Status, W-Stars, N-LvlName