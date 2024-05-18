
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.UI;

public class LevelHandler : MonoBehaviour
{
    public GridManager gridScript;
    public TextAsset wordsTextAsset, numTextAsset, letTextAsset, fruitTextAsset, vegTextAsset;
    public GameObject levelPrefab, prefabParent;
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

    private void OnEnable() {
        // Debug.Log(text);
        // GenerateWordLevels();
        // GenerateNumberLevels();
        // GenerateLetterLevels();
        // GenerateFruitLevels();
        GenerateVegLevels();
    }

    void GenerateWordLevels(){
        string jsonString  = wordsTextAsset.text;
        WordJson JsonData = JsonUtility.FromJson<WordJson>(jsonString);
        List<WordLevel> wordLevelList = JsonData.WordsData;
        foreach(var item in JsonData.WordsData){wordL.Add(item.L); wordW.Add(item.W); wordS.Add(item.S); wordT.Add(item.T); }

        for(int i = 0; i < wordL.Count; i++){
            GameObject lGo = Instantiate(levelPrefab, prefabParent.transform);
            lGo.GetComponent<Level>().lvlNumber.text = wordL[i].ToString();
            lGo.GetComponent<Level>().lvlName.text = wordW[i];
        }
    }

    void GenerateNumberLevels(){
        string jsonString = numTextAsset.text;
        NumJson JsonData = JsonUtility.FromJson<NumJson>(jsonString);
        List<NumLevel> numLevelList = JsonData.NumbersData;
        foreach (var item in JsonData.NumbersData) { numL.Add(item.L); numN.Add(item.N); numS.Add(item.S); numW.Add(item.W); }

        for (int i = 0; i < numL.Count; i++)
        {
            GameObject lGo = Instantiate(levelPrefab, prefabParent.transform);
            lGo.GetComponent<Level>().lvlNumber.text = numL[i].ToString();
            lGo.GetComponent<Level>().lvlName.text = numN[i].ToString();
        }
    }

    void GenerateLetterLevels(){
        string jsonString = letTextAsset.text;
        LetJson JsonData = JsonUtility.FromJson<LetJson>(jsonString);
        List<LetLevel> letterLevelList = JsonData.LettersData;
        foreach (var item in JsonData.LettersData) { letL.Add(item.L); letC.Add(item.C); letS.Add(item.S); letW.Add(item.W); }

        for (int i = 0; i < letL.Count; i++)
        {
            GameObject lGo = Instantiate(levelPrefab, prefabParent.transform);
            lGo.GetComponent<Level>().lvlNumber.text = letL[i].ToString();
            lGo.GetComponent<Level>().lvlName.text = letC[i].ToString();
        }
    }

    void GenerateFruitLevels(){
        string jsonString = fruitTextAsset.text;
        FruitJson JsonData = JsonUtility.FromJson<FruitJson>(jsonString);
        List<FruitLevel> fruitLevelList = JsonData.FruitsData;
        foreach (var item in JsonData.FruitsData) { fruL.Add(item.L); fruN.Add(item.N); fruS.Add(item.S); fruW.Add(item.W); }

        for (int i = 0; i < fruL.Count; i++)
        {
            GameObject lGo = Instantiate(levelPrefab, prefabParent.transform);
            lGo.GetComponent<Level>().lvlNumber.text = fruL[i].ToString();
            lGo.GetComponent<Level>().lvlName.text = fruN[i].ToString();
        }
    }

    void GenerateVegLevels(){
        string jsonString = vegTextAsset.text;
        VegJson JsonData = JsonUtility.FromJson<VegJson>(jsonString);
        List<VegLevel> vegLevelList = JsonData.VegData;
        foreach (var item in JsonData.VegData) { vegL.Add(item.L); vegN.Add(item.N); vegS.Add(item.S); vegW.Add(item.W); }

        for (int i = 0; i < vegL.Count; i++)
        {
            GameObject lGo = Instantiate(levelPrefab, prefabParent.transform);
            lGo.GetComponent<Level>().lvlNumber.text = vegL[i].ToString();
            lGo.GetComponent<Level>().lvlName.text = vegN[i].ToString();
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