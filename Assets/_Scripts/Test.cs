using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Test : MonoBehaviour
{
    public TMP_Text word;
    public string letters;
    string test = "W";

    private void OnEnable() {
        word.text = letters;
        Debug.Log(word.text);
        Debug.Log(letters);
        Debug.Log(word.text==letters);
        Debug.Log(test==letters);
    }
}
