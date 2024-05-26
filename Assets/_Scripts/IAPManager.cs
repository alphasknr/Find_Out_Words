using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;

[Serializable]
public class ConsumableItem {
    public string Id;
}
[Serializable]
public class NonConsumableItem
{
    public string Id;

}
[Serializable]
public class SubscriptionItem
{
    public string Id;
}

public class IAPManager : MonoBehaviour, IDetailedStoreListener
{
    IStoreController m_StoreContoller;

    public ConsumableItem thrHelps, tenHelps, tweHelps, fifHelps;
    public NonConsumableItem adFree, douCoins;
    public Button threeHBtn, tenHBtn, twentyHBtn, fiftyHBtn, adFreeBtn, doubleCoinsBtn, dxBtn, shopBtn1, shopBtn2;
    public TMP_Text threeHPrice, tenHPrice, twentyHPrice, fifyHPrice, adFreePrice, doubleCoinsPrice, dxPrice;
    bool isAdfree = false, isDouble = false;

    public Button donateBtn;

    private void Start()
    {
        threeHBtn.onClick.AddListener(On3HelpClick);
        tenHBtn.onClick.AddListener(On10HelpsClick);
        twentyHBtn.onClick.AddListener(On20HelpsClick);
        fiftyHBtn.onClick.AddListener(On50HelpsClick);
        adFreeBtn.onClick.AddListener(OnAdfreeClick);
        doubleCoinsBtn.onClick.AddListener(OnDoubleCoinsClick);
        dxBtn.onClick.AddListener(OnDoubleCoinsClick);
        shopBtn1.onClick.AddListener(UpdatePrice);
        shopBtn2.onClick.AddListener(UpdatePrice);
        donateBtn.onClick.AddListener(OnDonateClicked);
     
        SetupBuilder();
    }

    public void OnDonateClicked(){
        Application.OpenURL("https://www.paypal.com/paypalme/Krupanandareddy?country.x=IN&locale.x=en_GB");
    }

    void SetupBuilder()
    {
        var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());

        builder.AddProduct(thrHelps.Id, ProductType.Consumable);
        builder.AddProduct(tenHelps.Id, ProductType.Consumable);
        builder.AddProduct(tweHelps.Id, ProductType.Consumable);
        builder.AddProduct(fifHelps.Id, ProductType.Consumable);
        builder.AddProduct(adFree.Id, ProductType.NonConsumable);
        builder.AddProduct(douCoins.Id, ProductType.NonConsumable);

        UnityPurchasing.Initialize(this, builder);
    }
    public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
    {
        // print("Success");
        m_StoreContoller = controller;
        CheckNonConsumable(adFree.Id);
        CheckNonConsumable(douCoins.Id);
    }

    public void On3HelpClick(){
        // Debug.Log("Get 3 Helps");
        m_StoreContoller.InitiatePurchase(thrHelps.Id);
    }
    public void On10HelpsClick(){
        // Debug.Log("Get 10 Helps");
        m_StoreContoller.InitiatePurchase(tenHelps.Id);
    }
    public void On20HelpsClick(){
        // Debug.Log("Get 20 Helps");
        m_StoreContoller.InitiatePurchase(tweHelps.Id);
    }
    public void On50HelpsClick(){
        // Debug.Log("Get 50 Helps");
        m_StoreContoller.InitiatePurchase(fifHelps.Id);
    }
    public void OnAdfreeClick(){
        // Debug.Log("Go Ad Free");
        m_StoreContoller.InitiatePurchase(adFree.Id);
    }
    public void OnDoubleCoinsClick(){
        // Debug.Log("Get 2X Rewards");
        m_StoreContoller.InitiatePurchase(douCoins.Id);
    }

    //processing purchase
    public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs purchaseEvent)
    {
        //Retrive the purchased product
        var product = purchaseEvent.purchasedProduct;

        print("Purchase Complete" + product.definition.id);

        if(product.definition.id == thrHelps.Id){ AddHints(3);}
        else if(product.definition.id == tenHelps.Id){ AddHints(10);}
        else if(product.definition.id == tweHelps.Id){ AddHints(20);}
        else if(product.definition.id == fifHelps.Id){ AddHints(50);}

        // else if(product.definition.id == douCoins.Id){
        //     PlayerPrefs.SetInt(Constants.DoubleCoins, 1);
        //     doubleCoinsBtn.interactable = false;
        //     dxBtn.interactable = false;
        //     isDouble = true;
        //     doubleCoinsPrice.text = "Paid";
        //     dxPrice.text = "Paid";
        //     FindAnyObjectByType<FlagContent>().LoadPlayerPrefs();
        // }
        // else if(product.definition.id == adFree.Id){
        //     PlayerPrefs.SetInt(Constants.AdFree, 1);
        //     Constants.AdfreeCode = 1;
        //     adFreeBtn.interactable = false;
        //     isAdfree = true;
        //     adFreePrice.text = "Paid";
        //     FindAnyObjectByType<Admobads>().RemoveAds();
        //     FindAnyObjectByType<Achievements>().AchieveCheck();
        // }

        return PurchaseProcessingResult.Complete;
    }

    public void AddHints(int pHint){
        Eternals.Hints += pHint;
        FlowManager.Instance.afterSalesText.text = "You have received <color=yellow>" + pHint +" Hints";
        FlowManager.Instance.afterSalePopup.SetActive(true);
        PlayerPrefs.SetInt(Codes.HintCode, Eternals.Hints);
        FlowManager.Instance.hintsText.text = Eternals.Hints.ToString();
    }

    public void AddCoins(int pCoin){
        Eternals.Coins += pCoin;
        FlowManager.Instance.afterSalesText.text = "You have received <color=orange>" + pCoin + " coins";
        FlowManager.Instance.afterSalePopup.SetActive(true);
        PlayerPrefs.SetInt(Codes.CoinCode, Eternals.Coins);
        FlowManager.Instance.coinsText.text = Eternals.Coins.ToString();
    }

    void CheckNonConsumable(string id) {
        if (m_StoreContoller!=null)
        {
            var product = m_StoreContoller.products.WithID(id);
            if (product!=null)
            {
                if (product.hasReceipt)//purchased
                {
                    if(id == douCoins.Id){
                        // PlayerPrefs.SetInt(Constants.DoubleCoins, 1);
                        // doubleCoinsBtn.interactable = false;
                        // dxBtn.interactable = false;
                        // isDouble = true;
                        // doubleCoinsPrice.text = "Paid";
                        // dxPrice.text = "Paid";
                        // dxBtn.gameObject.SetActive(false);
                        // FindAnyObjectByType<FlagContent>().LoadPlayerPrefs();
                    }
                    else if(id == adFree.Id){
                        PlayerPrefs.SetInt(Codes.AdFreeCode, 1);
                        Eternals.AdFree = 1;
                        adFreeBtn.interactable = false;
                        isAdfree = true;
                        adFreePrice.text = "Paid";
                        FindAnyObjectByType<Admobads>().RemoveAds();
                    }
                }
                else {
                    //ShowAds();
                }
            }
        }
    }

    public string ReturnLocalizedPrice(string id)// Product id
    {
        Product p = m_StoreContoller.products.WithID(id);
        decimal price = p.metadata.localizedPrice;
        string code = p.metadata.isoCurrencyCode;
        return price + " " + code;
    }

    public void UpdatePrice(){
        threeHPrice.text = ReturnLocalizedPrice(thrHelps.Id);
        tenHPrice.text = ReturnLocalizedPrice(tenHelps.Id);
        twentyHPrice.text = ReturnLocalizedPrice(tweHelps.Id);
        fifyHPrice.text = ReturnLocalizedPrice(fifHelps.Id);
        adFreePrice.text = ReturnLocalizedPrice(adFree.Id);
        doubleCoinsPrice.text = ReturnLocalizedPrice(douCoins.Id);
        dxPrice.text = ReturnLocalizedPrice(douCoins.Id);

        CheckNonConsumable(douCoins.Id);
        CheckNonConsumable(adFree.Id);
    }

    public void OnInitializeFailed(InitializationFailureReason error)
    {
        // print("failed" + error);
    }
    public void OnInitializeFailed(InitializationFailureReason error, string message)
    {
        // print("initialize failed" + error + message);
    }
    public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
    {
        // print("purchase failed" + failureReason);
    }

    public void OnPurchaseFailed(Product product, PurchaseFailureDescription failureDescription)
    {
        // print("purchase failed" + failureDescription);
    }
}