using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class GridManager : MonoBehaviour
{
    public GridType gridType;
    public GridLayoutGroup gridLayoutGroup;
    public string word;
    private Dictionary<char, char> flipMap;


    public TMP_Text[] wordGrid;
    public GridData[] grids;

    private void OnEnable() {
        SetGrid();
    }

    void SetGrid(){

        for (int i = 0; i < wordGrid.Length; i++)
        {
            wordGrid[i].gameObject.SetActive(false);
        }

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
            wordGrid[i].text = "WROD";
            wordGrid[i].fontSize = fontSize;
            wordGrid[i].GetComponent<Button>().onClick.RemoveAllListeners();
            wordGrid[i].GetComponent<Button>().onClick.AddListener(OnWordClick);
           
            wordGrid[i].gameObject.SetActive(true);
        }

        int rightIndex = Random.Range(0, totalWords);
        wordGrid[rightIndex].text = word;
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

    void InitializeFlipMap()
    {
        flipMap = new Dictionary<char, char>
        {
            {'A', '∀'}, {'B', '𐐒'}, {'C', 'Ↄ'}, {'D', '◖'}, {'E', 'Ǝ'}, {'F', 'Ⅎ'}, {'G', '⅁'},
            {'H', 'H'}, {'I', 'I'}, {'J', 'ſ'}, {'K', '⋊'}, {'L', '˥'}, {'M', 'W'}, {'N', 'И'},
            {'O', 'O'}, {'P', 'Ԁ'}, {'Q', 'Ὁ'}, {'R', 'ᴚ'}, {'S', 'S'}, {'T', '⊥'}, {'U', '∩'},
            {'V', 'Λ'}, {'W', 'M'}, {'X', 'X'}, {'Y', '⅄'}, {'Z', 'Z'},
            {'a', 'ɒ'}, {'b', 'q'}, {'c', 'ɔ'}, {'d', 'p'}, {'e', 'ǝ'}, {'f', 'ɟ'}, {'g', 'ƃ'},
            {'h', 'ɥ'}, {'i', 'ᴉ'}, {'j', 'ɾ'}, {'k', 'ʞ'}, {'l', 'ן'}, {'m', 'ɯ'}, {'n', 'u'},
            {'o', 'o'}, {'p', 'd'}, {'q', 'b'}, {'r', 'ɹ'}, {'s', 's'}, {'t', 'ʇ'}, {'u', 'n'},
            {'v', 'ʌ'}, {'w', 'ʍ'}, {'x', 'x'}, {'y', 'ʎ'}, {'z', 'z'},
            {'0', '0'}, {'1', '1'}, {'2', '↊'}, {'3', 'Ɛ'}, {'4', 'ᔭ'}, {'5', '5'}, {'6', '9'},
            {'7', 'Ɫ'}, {'8', '8'}, {'9', '6'}
        };
    }

    string FlipText(string text)
    {
        char[] charArray = text.ToCharArray();
        for (int i = 0; i < charArray.Length; i++)
        {
            if (flipMap.ContainsKey(charArray[i]))
            {
                charArray[i] = flipMap[charArray[i]];
            }
        }
        return new string(charArray);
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