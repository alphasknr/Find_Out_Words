using UnityEngine;
using UnityEngine.UI;
using GoogleMobileAds.Api;
using System.Collections;

public class Admobads : MonoBehaviour
{
    readonly string Banner = "ca-app-pub-5723481384418532/4444628881";
    readonly string Interstitial = "ca-app-pub-5723481384418532/5910921085";
    readonly string Rewardvideo = "ca-app-pub-5723481384418532/6681077279";

    public GameObject rewardObject;
    private string rewardType;

    private BannerView bannerView;
    private InterstitialAd interstitialAd;
    private RewardedAd rewardedAd;
    public Button coinsBtn, hintsBtn;

    public void Start()
    {
        hintsBtn.onClick.AddListener(delegate {ShowGiftRewardAd("Hints");});
        coinsBtn.onClick.AddListener(delegate {ShowGiftRewardAd("Coins");});
        Eternals.AdFree = PlayerPrefs.GetInt(Codes.AdFreeCode);
        StartCoroutine(CheckRewardStatusForObject());
        AdsInitialization();
    }

    public void AdsInitialization(){
        if(Eternals.AdFree == 1){Debug.Log("All Ads are Removed"); return;}

        MobileAds.RaiseAdEventsOnUnityMainThread = true;
        MobileAds.Initialize(initStatus => { });

        LoadBannerAd();
        LoadInterstitialAd();
        LoadRewardedAd();
    }

    public void RemoveAds(){
        Debug.Log("Removed Ads and Destroying all Ad Views");
        HideBanner();
        bannerView.Destroy();
        interstitialAd.Destroy();
        rewardedAd.Destroy();
    }

    //------------------------------------------------------------- BANNER AD ------------------------------------------------------//

    #region Banner AD
    public void LoadBannerAd()
    {
        //create a banner
        CreateBannerView();

        //listen to banner events
        ListenToBannerEvents();

        //load the banner
        if (bannerView == null)
        {
            CreateBannerView();
        }

        var adRequest = new AdRequest();
        adRequest.Keywords.Add("unity-admob");

        // print("Loading banner Ad !!");
        bannerView.LoadAd(adRequest);//show the banner on the screen

        HideBanner();
    }

    void CreateBannerView()
    {
        if (bannerView != null)
        {
            DestroyBannerAd();
        }
        bannerView = new BannerView(Banner, AdSize.Banner, AdPosition.Bottom);
    }
    void ListenToBannerEvents()
    {
        bannerView.OnBannerAdLoaded += () =>
        {
            // Debug.Log("Banner view loaded an ad with response : " + bannerView.GetResponseInfo());
        };
        // Raised when an ad fails to load into the banner view.
        bannerView.OnBannerAdLoadFailed += (LoadAdError error) =>
        {
            // Debug.LogError("Banner view failed to load an ad with error : " + error);
        };
        // Raised when the ad is estimated to have earned money.
        bannerView.OnAdPaid += (AdValue adValue) =>
        {
            // Debug.Log("Banner view paid {0} {1}." + adValue.Value + adValue.CurrencyCode);
        };
        // Raised when an impression is recorded for an ad.
        bannerView.OnAdImpressionRecorded += () =>
        {
            // Debug.Log("Banner view recorded an impression.");
        };
        // Raised when a click is recorded for an ad.
        bannerView.OnAdClicked += () =>
        {
            // Debug.Log("Banner view was clicked.");
        };
        // Raised when an ad opened full screen content.
        bannerView.OnAdFullScreenContentOpened += () =>
        {
            // Debug.Log("Banner view full screen content opened.");
        };
        // Raised when the ad closed full screen content.
        bannerView.OnAdFullScreenContentClosed += () =>
        {
            // Debug.Log("Banner view full screen content closed.");
        };
    }
    public void DestroyBannerAd()
    {

        if (bannerView != null)
        {
            // print("Destroying banner Ad");
            bannerView.Destroy();
            bannerView = null;
        }
    }

    public void HideBanner(){
        bannerView.Hide();
    }

    public void ShowBanner(){
       if (bannerView != null)
        {
            bannerView.Show();
        }
    }
    #endregion

    //----------------------------------------------------------- INTERSTITIAL ADS --------------------------------------------------//

    #region Interstitial
    public void LoadInterstitialAd()
    {

        if (interstitialAd != null)
        {
            interstitialAd.Destroy();
            interstitialAd = null;
        }
        var adRequest = new AdRequest();
        adRequest.Keywords.Add("unity-admob");

        InterstitialAd.Load(Interstitial, adRequest, (InterstitialAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null)
            {
                // print("Interstitial ad failed to load" + error);
                return;
            }

            // print("Interstitial ad loaded !!" + ad.GetResponseInfo());

            interstitialAd = ad;
            InterstitialEvent(interstitialAd);
        });

    }

    public void InterstitialEvent(InterstitialAd ad)
    {
        // Raised when the ad is estimated to have earned money.
        ad.OnAdPaid += (AdValue adValue) =>
        {
            // Debug.Log("Interstitial ad paid {0} {1}." +
                // adValue.Value +
                // adValue.CurrencyCode);
        };
        // Raised when an impression is recorded for an ad.
        ad.OnAdImpressionRecorded += () =>
        {
            // Debug.Log("Interstitial ad recorded an impression.");
        };
        // Raised when a click is recorded for an ad.
        ad.OnAdClicked += () =>
        {
            // Debug.Log("Interstitial ad was clicked.");
        };
        // Raised when an ad opened full screen content.
        ad.OnAdFullScreenContentOpened += () =>
        {
            // Debug.Log("Interstitial ad full screen content opened.");
        };
        // Raised when the ad closed full screen content.
        ad.OnAdFullScreenContentClosed += () =>
        {
            LoadInterstitialAd();
            // Debug.Log("Interstitial ad full screen content closed.");
        };
        // Raised when the ad failed to open full screen content.
        ad.OnAdFullScreenContentFailed += (AdError error) =>
        {
            LoadInterstitialAd();
            // Debug.LogError("Interstitial ad failed to open full screen content " +
            //    "with error : " + error);
        };
    }

    public void ShowInterstitialAd(){
        if(Eternals.AdFree == 1 || Eternals.TotalLevels < 10) { return;}

        if(!interstitialAd.CanShowAd()){
            FlowManager.Instance.warningText.text = "Check your Network Connection!";
            return;
        }

        int x = UnityEngine.Random.Range(1, 4);
        if(x != 2 && Eternals.AdFree != 1) {interstitialAd.Show();}
    }

    #endregion

    //------------------------------------------------------------- REWARDED ADS -------------------------------------------------------//

    IEnumerator CheckRewardStatusForObject(){
        while(true){
            yield return new WaitForSeconds(120f);
            if(rewardedAd.CanShowAd()){rewardObject.SetActive(true);}
        }
    }

    #region Rewarded AD
    public void LoadRewardedAd()
    {

        if (rewardedAd != null)
        {
            rewardedAd.Destroy();
            rewardedAd = null;
        }
        var adRequest = new AdRequest();
        adRequest.Keywords.Add("unity-admob");

        RewardedAd.Load(Rewardvideo, adRequest, (RewardedAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null)
            {
                // print("Rewarded failed to load" + error);
                rewardObject.SetActive(false);
                return;
            }

            // print("Rewarded ad loaded !!");
           
            rewardedAd = ad;
            RewardedAdEvents(rewardedAd);
        });
    }

    public void ShowRewardedAd()
    {
        if (rewardedAd != null && rewardedAd.CanShowAd())
        {
            rewardedAd.Show((Reward reward) =>
            {
                // print("Give reward to player !!");
                if(rewardType == "Coins"){
                    Eternals.Coins += 1000;
                    FlowManager.Instance.afterSalesText.text = "You have received <color=orange> 1000 coins";
                    FlowManager.Instance.afterSalePopup.SetActive(true);
                    PlayerPrefs.SetInt(Codes.CoinCode, Eternals.Coins);
                    FlowManager.Instance.coinsText.text = Eternals.Coins.ToString();
                }
                else if(rewardType == "Hints"){
                    Eternals.Hints += 1;
                    FlowManager.Instance.afterSalesText.text = "You have received <color=yellow> 1 Hint";
                    FlowManager.Instance.afterSalePopup.SetActive(true);
                    PlayerPrefs.SetInt(Codes.HintCode, Eternals.Hints);
                    FlowManager.Instance.hintsText.text = Eternals.Hints.ToString();
                }
            });
        }
        else
        {
            // print("Rewarded ad not ready");
            FlowManager.Instance.warningText.text = "Rewarded Ad is not Loaded, Try Again!";
            StartCoroutine(CloseWarning());
        }
    }

    IEnumerator CloseWarning()
    {
        FlowManager.Instance.warningPopup.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        FlowManager.Instance.warningPopup.SetActive(false);
    }

    public void RewardedAdEvents(RewardedAd ad)
    {
        // Raised when the ad is estimated to have earned money.
        ad.OnAdPaid += (AdValue adValue) =>
        {
            // Debug.Log("Rewarded ad paid ");
        };
        // Raised when an impression is recorded for an ad.
        ad.OnAdImpressionRecorded += () =>
        {
            // Debug.Log("Rewarded ad recorded an impression.");
        };
        // Raised when a click is recorded for an ad.
        ad.OnAdClicked += () =>
        {
            // Debug.Log("Rewarded ad was clicked.");
        };
        // Raised when an ad opened full screen content.
        ad.OnAdFullScreenContentOpened += () =>
        {
            // Debug.Log("Rewarded ad full screen content opened.");
        };
        // Raised when the ad closed full screen content.
        ad.OnAdFullScreenContentClosed += () =>
        {
            LoadRewardedAd();
            // Debug.Log("Rewarded ad full screen content closed.");
        };
        // Raised when the ad failed to open full screen content.
        ad.OnAdFullScreenContentFailed += (AdError error) =>
        {
            LoadRewardedAd();
            // Debug.LogError("Rewarded ad failed to open full screen content with error : " + error);
        };
    }

    #endregion

    public void ShowGiftRewardAd(string pReward)
    {
        rewardType = pReward;
        ShowRewardedAd();
    }


}
