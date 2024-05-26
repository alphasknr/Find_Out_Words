using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using GooglePlayGames;
using UnityEngine.UI;
using GooglePlayGames.BasicApi;
using UnityEngine.SocialPlatforms;

public class PlayGamesManager : MonoBehaviour
{
    public TextMeshProUGUI DetailsText;
    public Button gpgsSignin;

    public bool isLogin = false;
    // Start is called before the first frame update
    void Start()
    {
        gpgsSignin.onClick.AddListener(ShowLeaderboard);
        if(!isLogin){ SignIn();}
    }

    public void SignIn()
    {
        PlayGamesPlatform.Activate();
        PlayGamesPlatform.Instance.Authenticate(ProcessAuthentication);
    }
    
    internal void ProcessAuthentication(SignInStatus status)
    {
        if (status == SignInStatus.Success)
        {
            // Continue with Play Games Services
            isLogin = true;

            string name = PlayGamesPlatform.Instance.GetUserDisplayName();
            string id = PlayGamesPlatform.Instance.GetUserId();
            string ImgUrl = PlayGamesPlatform.Instance.GetUserImageUrl();


            DetailsText.text = "Success \n "+name;

        }
        else
        {
            isLogin = false;
            DetailsText.text = "Sign in Failed!!";

            // Disable your integration with Play Games Services or show a login button
            // to ask users to sign-in. Clicking it should call
            // PlayGamesPlatform.Instance.ManuallyAuthenticate(ProcessAuthentication).
        }
    }

    public void ShowAchievements(){
        Social.ShowAchievementsUI();
    }

    public void GPGSCheckAchievements(){
        int f = Eternals.TotalLevels;
        LeaderboardPostScore(f);
        // if(f >= 1){DoGrantAchievement(GPGSIds.achievement_firstflag);}
        // else if(f == 10){DoGrantAchievement(GPGSIds.achievement_decaflags);}
        // else if(f == 25){DoGrantAchievement(GPGSIds.achievement_silverflags);}
        // else if(f == 50){DoGrantAchievement(GPGSIds.achievement_halfcenturyflags);}
        // else if(f == 75){DoGrantAchievement(GPGSIds.achievement_jubileeflags);}
        // else if(f == 100){DoGrantAchievement(GPGSIds.achievement_centuryflags);}
        // else if(f == 150){DoGrantAchievement(GPGSIds.achievement_sesquicentennialflags);}
    }

    public void DoGrantAchievement(string pAchievement){
        Social.ReportProgress(pAchievement, 100.00f, (bool Success) => {
            if (Success){
                Debug.Log(pAchievement + " Unlocked");
            }
            else{
                Debug.Log(pAchievement + " is not Unlocked");
            }
        });
    }

    public void ShowLeaderboard(){
        Social.ShowLeaderboardUI();
    }

    public void LeaderboardPostScore(int pScore){
        // Social.ReportScore(pScore, GPGSIds.leaderboard_flagscoreleaderboard, (bool Success) => {
        //     if(Success){
        //         Debug.Log(pScore + " Posted");
        //     }
        //     else{
        //         Debug.Log("Score is not Posted");
        //     }
        // });
    }
}
