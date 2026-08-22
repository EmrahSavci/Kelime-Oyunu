using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopProductButton : MonoBehaviour
{
    [Header("Product")]
    [SerializeField]
    private ShopProductType productType;


    [Header("UI")]
    [SerializeField]
    private Button purchaseButton;

    [SerializeField]
    private TMP_Text priceText;


    [Header("Coin Animation")]
    [Tooltip(
        "Coinlerin çıkacağı nokta. " +
        "Coin paketinin iconu veya paneli olabilir."
    )]
    [SerializeField]
    private RectTransform coinStartPosition;


    private IEnumerator Start()
    {
        // IAPManager'ın oluşmasını bekle
        while (IAPManager.Instance == null)
            yield return null;


        IAPManager.Instance.ProductsUpdated +=
            RefreshUI;

        IAPManager.Instance.PurchaseResolved +=
            OnPurchaseResolved;


        RefreshUI();
        purchaseButton.onClick.AddListener(Buy);
    }


    private void OnDestroy()
    {
        if (IAPManager.Instance == null)
            return;


        IAPManager.Instance.ProductsUpdated -=
            RefreshUI;

        IAPManager.Instance.PurchaseResolved -=
            OnPurchaseResolved;
    }


    public void Buy()
    {
        if (IAPManager.Instance == null)
            return;


        bool purchaseStarted =
            IAPManager.Instance.BuyProduct(
                productType,
                coinStartPosition
            );


        if (purchaseStarted)
        {
            purchaseButton.interactable =
                false;
        }
    }


    private void RefreshUI()
    {
        if (IAPManager.Instance == null)
            return;


        // Remove Ads zaten alınmış
        if (productType ==
                ShopProductType.RemoveAds &&
            IAPManager.Instance.AdsRemoved)
        {
            purchaseButton.interactable =
                false;


            if (priceText != null)
                priceText.text = "Owned";


            return;
        }


        string price =
            IAPManager.Instance
                .GetLocalizedPrice(
                    productType
                );


        if (!string.IsNullOrEmpty(price) &&
            priceText != null)
        {
            priceText.text = price;
        }


        purchaseButton.interactable =
            IAPManager.Instance
                .IsProductAvailable(
                    productType
                );
    }


    private void OnPurchaseResolved(
        string productId,
        bool success)
    {
        string myProductId =
            IAPManager.Instance
                .GetProductId(
                    productType
                );


        if (productId != myProductId)
            return;


        RefreshUI();
    }
}