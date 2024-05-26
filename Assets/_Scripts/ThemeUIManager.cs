using System;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ThemeUIManager : MonoBehaviour
{
    public ThemeNumber themeType;
    public ThemeAssets tOne, tTwo, tThree;

    public Image[] mainBg, menuRect, menuSq, optionRect, optionSq, bigPopup, smallPopup, gridBg;

    public Button[] themeBtns;

    int themeCode = 2;

    private void OnEnable() {
        if(themeType == ThemeNumber.none){return;}
        CheckTheme();
    }

    private void Start() {
        if(PlayerPrefs.HasKey(Codes.ThemeCode)){
            themeCode = PlayerPrefs.GetInt(Codes.ThemeCode);
            SetTheme(themeCode);
        }

        themeBtns[0].onClick.AddListener(delegate {SetTheme(1);});
        themeBtns[1].onClick.AddListener(delegate {SetTheme(2);});
        themeBtns[2].onClick.AddListener(delegate {SetTheme(3);});
    }

    public void CheckTheme(){
        if (themeType == ThemeNumber.Theme1) { SetTheme(1); }
        else if (themeType == ThemeNumber.Theme2) { SetTheme(2); }
        else if (themeType == ThemeNumber.Theme3) { SetTheme(3); }
    }

    public void SetTheme(int th){
        foreach(Button btn in themeBtns){btn.interactable = true;}
        // Debug.Log(th);
        themeCode = th;
        themeBtns[th-1].interactable = false;
        if (th == 1) {ChangeTheme(tOne);}
        else if(th == 2) {ChangeTheme(tTwo);}
        else if(th == 3) {ChangeTheme(tThree);}
      
        PlayerPrefs.SetInt(Codes.ThemeCode,themeCode);
    }

    public void ChangeTheme(ThemeAssets ta){
        foreach(Image img in mainBg){img.sprite = ta.mainBg;}
        foreach(Image img in menuRect){img.sprite = ta.menuRect;}
        foreach(Image img in menuSq){img.sprite = ta.menuSq;}
        foreach(Image img in optionRect){img.sprite = ta.optionRect;}
        foreach(Image img in optionSq){img.sprite = ta.optionSq;}
        foreach(Image img in bigPopup){img.sprite = ta.bigPopup;}
        foreach(Image img in smallPopup){img.sprite = ta.smallPopup;}
        foreach(Image img in gridBg){img.sprite = ta.gridBg;}

        FlowManager.Instance.levelBgSprite = ta.levelBg;

        // foreach(TMP_Text txt in optionRectText){txt.color = ta.optionRectTextCol;}
    }

    public enum ThemeNumber
    {
        none, Theme1, Theme2, Theme3
    }
}

[Serializable]
public class ThemeAssets
{
    public Sprite mainBg, menuRect, menuSq, optionRect, optionSq, bigPopup, smallPopup, levelBg, gridBg;

}
