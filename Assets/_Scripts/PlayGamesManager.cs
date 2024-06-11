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
    public Button gpgsSignin;

    public bool isLogin = false;
    // Start is called before the first frame update
    void Start()
    {
        gpgsSignin.onClick.AddListener(ShowLeaderboard);
        SignIn();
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


            Debug.Log("Success " + name);

        }
        else
        {
            isLogin = false;
            Debug.Log("Login Failed  " + name);

            // Disable your integration with Play Games Services or show a login button
            // to ask users to sign-in. Clicking it should call
            // PlayGamesPlatform.Instance.ManuallyAuthenticate(ProcessAuthentication).
        }
    }

    public void ShowAchievements(){
        Social.ShowAchievementsUI();
    }

    public void GPGSCheckAchievements(){
        int s = Eternals.TotalStars;
        int l = Eternals.TotalLevels;
        LeaderboardPostStars(s);
        LeaderboardPostLevels(l);
        if(s == 100){DoGrantAchievement(GPGSIds.achievement_100_stars);}
        else if(s == 500){DoGrantAchievement(GPGSIds.achievement_500_stars);}
        else if(s == 1000){DoGrantAchievement(GPGSIds.achievement_1000_stars);}
        else if(s == 2500){DoGrantAchievement(GPGSIds.achievement_2500_stars);}
        else if(s == 4000){DoGrantAchievement(GPGSIds.achievement_4000_stars);}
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
        if(!isLogin){SignIn();}
        Social.ShowLeaderboardUI();
    }

    public void LeaderboardPostStars(int pScore){
        Social.ReportScore(pScore, GPGSIds.leaderboard_most_number_of_stars_earned, (bool Success) => {
            if(Success){
                Debug.Log(pScore + " Posted");
            }
            else{
                Debug.Log("Score is not Posted");
            }
        });
    }

    public void LeaderboardPostLevels(int pScore)
    {
        Social.ReportScore(pScore, GPGSIds.leaderboard_most_number_of_levels_played, (bool Success) =>
        {
            if (Success)
            {
                Debug.Log(pScore + " Posted");
            }
            else
            {
                Debug.Log("Score is not Posted");
            }
        });
    }
}
