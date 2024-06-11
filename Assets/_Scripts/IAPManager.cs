using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;
using System.Collections;

[Serializable]
public class ConsumableItem { public string Id;}
[Serializable]
public class NonConsumableItem { public string Id;}

public class IAPManager : MonoBehaviour, IDetailedStoreListener
{
    IStoreController m_StoreContoller;

    public ConsumableItem thrHelp, fiveHelp, tenHelp;
    public NonConsumableItem adFree;
    public Button[] shopBtns;
    public Button[] buyBtns;
    public TMP_Text[] itemPrices;
    bool isAdfree = false;

    public Button donateBtn;

    private void Start()
    {
        foreach(Button btn in shopBtns){btn.onClick.AddListener(UpdatePrice);}
        buyBtns[0].onClick.AddListener(delegate {BuyHintsFree(1, 500);});
        buyBtns[1].onClick.AddListener(delegate {BuyHintsFree(3, 1300);});
        buyBtns[2].onClick.AddListener(delegate {BuyHintsFree(5, 2000);});
        buyBtns[3].onClick.AddListener(delegate {BuyHintsFree(10, 3700);});
        
        // buyBtns[4].onClick.AddListener(delegate {FindAnyObjectByType<Admobads>().ShowGiftRewardAd("Hints");});

        buyBtns[5].onClick.AddListener(delegate {m_StoreContoller.InitiatePurchase(adFree.Id);});
        buyBtns[6].onClick.AddListener(delegate {m_StoreContoller.InitiatePurchase(thrHelp.Id);});
        buyBtns[7].onClick.AddListener(delegate {m_StoreContoller.InitiatePurchase(fiveHelp.Id);});
        buyBtns[8].onClick.AddListener(delegate {m_StoreContoller.InitiatePurchase(tenHelp.Id);});
        
        // donateBtn.onClick.AddListener(OnDonateClicked);
     
        SetupBuilder();
    }

    public void BuyHintsFree(int pHints, int pCoins){
        if(Eternals.Coins < pCoins){
            FlowManager.Instance.warningText.text = "Not Enough Coins";
            StartCoroutine(CloseWarning());
            return;
        }

        Eternals.Coins -= pCoins;
        Eternals.Hints += pHints;
        FlowManager.Instance.afterSalesText.text = "You have received " + pHints + " Hints";
        FlowManager.Instance.afterSalePopup.SetActive(true);
        FlowManager.Instance.SavePlayerPrefs();
    }

    IEnumerator CloseWarning(){
        FlowManager.Instance.warningPopup.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        FlowManager.Instance.warningPopup.SetActive(false);
    }

    public void OnDonateClicked(){
        Application.OpenURL("https://www.paypal.com/paypalme/Krupanandareddy?country.x=IN&locale.x=en_GB");
    }

    void SetupBuilder()
    {
        var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());

        builder.AddProduct(thrHelp.Id, ProductType.Consumable);
        builder.AddProduct(fiveHelp.Id, ProductType.Consumable);
        builder.AddProduct(tenHelp.Id, ProductType.Consumable);
        builder.AddProduct(adFree.Id, ProductType.NonConsumable);

        UnityPurchasing.Initialize(this, builder);
    }
    public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
    {
        // print("Success");
        m_StoreContoller = controller;
        CheckNonConsumable(adFree.Id);
    }

    //processing purchase
    public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs purchaseEvent)
    {
        //Retrive the purchased product
        var product = purchaseEvent.purchasedProduct;

        print("Purchase Complete" + product.definition.id);

        if(product.definition.id == thrHelp.Id){ AddHints(3);}
        else if(product.definition.id == fiveHelp.Id){ AddHints(5);}
        else if(product.definition.id == tenHelp.Id){ AddHints(10);}
        else if(product.definition.id == adFree.Id){
            PlayerPrefs.SetInt(Codes.AdFreeCode, 1);
            Eternals.AdFree = 1;
            buyBtns[5].interactable = false;
            isAdfree = true;
            itemPrices[5].text = "Paid";
            FindAnyObjectByType<Admobads>().RemoveAds();
        }

        return PurchaseProcessingResult.Complete;
    }

    public void AddHints(int pHint){
        Eternals.Hints += pHint;
        FlowManager.Instance.afterSalesText.text = "You have received <color=yellow>" + pHint +" Hints";
        FlowManager.Instance.afterSalePopup.SetActive(true);
        FlowManager.Instance.SavePlayerPrefs();
    }

    public void AddCoins(int pCoin){
        Eternals.Coins += pCoin;
        FlowManager.Instance.afterSalesText.text = "You have received <color=orange>" + pCoin + " coins";
        FlowManager.Instance.afterSalePopup.SetActive(true);
        FlowManager.Instance.SavePlayerPrefs();
    }

    void CheckNonConsumable(string id) {
        if (m_StoreContoller!=null)
        {
            var product = m_StoreContoller.products.WithID(id);
            if (product!=null)
            {
                if (product.hasReceipt)//purchased
                {
                    if(id == adFree.Id){
                        PlayerPrefs.SetInt(Codes.AdFreeCode, 1);
                        Eternals.AdFree = 1;
                        buyBtns[5].interactable = false;
                        isAdfree = true;
                        itemPrices[5].text = "Paid";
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
        itemPrices[0].text = ReturnLocalizedPrice(adFree.Id);
        itemPrices[1].text = ReturnLocalizedPrice(thrHelp.Id);
        itemPrices[2].text = ReturnLocalizedPrice(fiveHelp.Id);
        itemPrices[3].text = ReturnLocalizedPrice(tenHelp.Id);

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