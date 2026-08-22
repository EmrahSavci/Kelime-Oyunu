using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Purchasing;

public class IAPManager : MonoBehaviour
{
    public static IAPManager Instance { get; private set; }

    // =========================
    // PRODUCT IDS
    // =========================

    public const string REMOVE_ADS =
        "remove_ads";

    public const string STARTER_PACK =
        "starter_pack_500";

    public const string TRAVELER_PACK =
        "traveler_pack_1500";

    public const string PIRATE_TREASURE =
        "pirate_treasure_4000";

    public const string KING_TREASURE =
        "king_treasure_10000";


    private const string REMOVE_ADS_SAVE_KEY =
        "RemoveAdsPurchased";


    private StoreController storeController;

    private readonly Dictionary<string, Product>
        fetchedProducts = new();


    private bool purchaseInProgress;

    private string currentProductId;

    private RectTransform currentCoinStartPosition;


    public bool IsInitialized { get; private set; }

    public bool AdsRemoved =>
        PlayerPrefs.GetInt(
            REMOVE_ADS_SAVE_KEY,
            0
        ) == 1;


    public event Action ProductsUpdated;

    public event Action<string, bool>
        PurchaseResolved;

    public event Action AdsRemovedEvent;


    private void Awake()
    {
        if (Instance != null &&
            Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }

    private async void Start()
    {
        await InitializeIAP();
    }

    private async System.Threading.Tasks.Task
        InitializeIAP()
    {
        storeController =
            UnityIAPServices.StoreController();


        // Events
        storeController.OnStoreDisconnected +=
            OnStoreDisconnected;

        storeController.OnProductsFetched +=
            OnProductsFetched;

        storeController.OnProductsFetchFailed +=
            OnProductsFetchFailed;

        storeController.OnPurchasesFetched +=
            OnPurchasesFetched;

        storeController.OnPurchasesFetchFailed +=
            OnPurchasesFetchFailed;

        storeController.OnPurchasePending +=
            OnPurchasePending;

        storeController.OnPurchaseFailed +=
            OnPurchaseFailed;


        // Store bağlantısı
        await storeController.Connect();


        // Ürünleri tanımla
        List<ProductDefinition> products =
            new List<ProductDefinition>
            {
                new ProductDefinition(
                    REMOVE_ADS,
                    ProductType.NonConsumable),

                new ProductDefinition(
                    STARTER_PACK,
                    ProductType.Consumable),

                new ProductDefinition(
                    TRAVELER_PACK,
                    ProductType.Consumable),

                new ProductDefinition(
                    PIRATE_TREASURE,
                    ProductType.Consumable),

                new ProductDefinition(
                    KING_TREASURE,
                    ProductType.Consumable)
            };


        // Store'dan ürün bilgilerini iste
        storeController.FetchProducts(products);
    }


    // =====================================================
    // PRODUCTS FETCHED
    // =====================================================

    private void OnProductsFetched(
        List<Product> products)
    {
        fetchedProducts.Clear();

        foreach (Product product in products)
        {
            fetchedProducts[
                product.definition.id
            ] = product;

            Debug.Log(
                $"IAP Product Loaded: " +
                $"{product.definition.id} - " +
                $"{product.metadata.localizedPriceString}"
            );
        }

        IsInitialized = true;

        ProductsUpdated?.Invoke();


        // Daha önce alınmış ürünleri kontrol et
        storeController.FetchPurchases();
    }


    private void OnProductsFetchFailed(
        ProductFetchFailed failure)
    {
        Debug.LogError(
            "IAP product fetch failed: " +
            failure
        );
    }


    // =====================================================
    // BUY
    // =====================================================

    public bool BuyProduct(
        ShopProductType productType,
        RectTransform coinStartPosition)
    {
        if (!IsInitialized)
        {
            Debug.LogWarning(
                "IAP henüz initialize olmadı."
            );

            return false;
        }

        if (purchaseInProgress)
        {
            Debug.LogWarning(
                "Başka bir satın alma devam ediyor."
            );

            return false;
        }


        string productId =
            GetProductId(productType);


        if (!fetchedProducts.ContainsKey(
                productId))
        {
            Debug.LogError(
                $"Product bulunamadı: {productId}"
            );

            return false;
        }


        // Remove Ads tekrar alınmasın
        if (productType ==
                ShopProductType.RemoveAds &&
            AdsRemoved)
        {
            Debug.Log(
                "Remove Ads zaten satın alınmış."
            );

            return false;
        }


        currentProductId = productId;

        currentCoinStartPosition =
            coinStartPosition;

        purchaseInProgress = true;


        Debug.Log(
            "Purchase started: " +
            productId
        );


        storeController.PurchaseProduct(
            productId
        );

        return true;
    }


    // =====================================================
    // SUCCESS
    // =====================================================

    private void OnPurchasePending(
        PendingOrder order)
    {
        foreach (
            var cartItem
            in order.CartOrdered.Items())
        {
            Product product =
                cartItem.Product;

            string productId =
                product.definition.id;


            Debug.Log(
                "Purchase successful: " +
                productId
            );


            ProcessPurchasedProduct(
                productId,
                order
            );

            // PurchaseProduct ile tek ürün
            // satın aldığımız için yeterli.
            return;
        }


        // Ürün bulunamazsa transaction
        // açık kalmasın.
        storeController.ConfirmPurchase(
            order
        );
    }


    private void ProcessPurchasedProduct(
        string productId,
        PendingOrder order)
    {
        // ===========================
        // REMOVE ADS
        // ===========================

        if (productId == REMOVE_ADS)
        {
            EnableRemoveAds();

            storeController.ConfirmPurchase(
                order
            );

            FinishPurchase(
                productId,
                true
            );

            return;
        }


        // ===========================
        // COIN PACK
        // ===========================

        int reward =
            GetCoinReward(productId);


        if (reward <= 0)
        {
            Debug.LogError(
                $"Coin reward bulunamadı: " +
                productId
            );

            storeController.ConfirmPurchase(
                order
            );

            FinishPurchase(
                productId,
                false
            );

            return;
        }


        bool isCurrentPurchase =
            currentProductId ==
            productId;


        RectTransform startPosition =
            isCurrentPurchase
                ? currentCoinStartPosition
                : null;


        /*
         * Kullanıcı mağazadan şu anda satın
         * aldıysa animasyon oynat.
         */
        if (startPosition != null &&
            CoinEarnAnimation.Instance != null)
        {
            CoinEarnAnimation.Instance.Play(
                reward,
                startPosition,
                () =>
                {
                    // Coin oyuncuya verildikten
                    // sonra transaction'ı onayla.
                    storeController
                        .ConfirmPurchase(order);

                    FinishPurchase(
                        productId,
                        true
                    );
                }
            );
        }

        /*
         * Örneğin oyun açılırken store daha
         * önce tamamlanmamış bir transaction
         * gönderdiyse Shop butonu ortada
         * olmayabilir.
         */
        else
        {
            CoinManager.Instance.AddGold(
                reward
            );

            storeController.ConfirmPurchase(
                order
            );

            FinishPurchase(
                productId,
                true
            );
        }
    }


    // =====================================================
    // PURCHASE FAILED
    // =====================================================

    private void OnPurchaseFailed(
        FailedOrder failedOrder)
    {
        Debug.LogWarning(
            "Purchase failed."
        );


        string failedProduct =
            currentProductId;


        purchaseInProgress = false;

        currentProductId = null;

        currentCoinStartPosition = null;


        if (!string.IsNullOrEmpty(
                failedProduct))
        {
            PurchaseResolved?.Invoke(
                failedProduct,
                false
            );
        }
    }


    // =====================================================
    // PREVIOUS PURCHASES
    // =====================================================

    private void OnPurchasesFetched(
        Orders orders)
    {
        /*
         * Coin paketleri Consumable olduğu
         * için restore edilmez.
         *
         * Remove Ads NonConsumable olduğu
         * için kontrol ediyoruz.
         */

        foreach (
            var confirmedOrder
            in orders.ConfirmedOrders)
        {
            foreach (
                var cartItem
                in confirmedOrder
                    .CartOrdered.Items())
            {
                string id =
                    cartItem
                        .Product
                        .definition
                        .id;


                if (id == REMOVE_ADS)
                {
                    EnableRemoveAds();
                }
            }
        }
    }


    private void OnPurchasesFetchFailed(
        PurchasesFetchFailureDescription
            failure)
    {
        Debug.LogWarning(
            "Purchases fetch failed: " +
            failure
        );
    }


    // =====================================================
    // REMOVE ADS
    // =====================================================

    private void EnableRemoveAds()
    {
        PlayerPrefs.SetInt(
            REMOVE_ADS_SAVE_KEY,
            1
        );

        PlayerPrefs.Save();


        AdsRemovedEvent?.Invoke();


        Debug.Log(
            "Ads Removed!"
        );
    }


    // =====================================================
    // RESTORE
    // =====================================================

    public void RestorePurchases()
    {
        if (storeController == null)
            return;


        storeController.RestoreTransactions(
            (success, error) =>
            {
                if (success)
                {
                    Debug.Log(
                        "Restore işlemi tamamlandı."
                    );
                }
                else
                {
                    Debug.LogError(
                        "Restore failed: " +
                        error
                    );
                }
            });
    }


    // =====================================================
    // PRODUCT HELPERS
    // =====================================================

    public string GetProductId(
        ShopProductType type)
    {
        switch (type)
        {
            case ShopProductType.RemoveAds:
                return REMOVE_ADS;

            case ShopProductType.StarterPack:
                return STARTER_PACK;

            case ShopProductType.TravelerPack:
                return TRAVELER_PACK;

            case ShopProductType.PirateTreasure:
                return PIRATE_TREASURE;

            case ShopProductType.KingTreasure:
                return KING_TREASURE;
        }


        return string.Empty;
    }


    private int GetCoinReward(
        string productId)
    {
        switch (productId)
        {
            case STARTER_PACK:
                return 500;

            case TRAVELER_PACK:
                return 1500;

            case PIRATE_TREASURE:
                return 4000;

            case KING_TREASURE:
                return 10000;
        }


        return 0;
    }


    // =====================================================
    // PRICE
    // =====================================================

    public string GetLocalizedPrice(
        ShopProductType type)
    {
        string id =
            GetProductId(type);


        if (fetchedProducts.TryGetValue(
                id,
                out Product product))
        {
            return product
                .metadata
                .localizedPriceString;
        }


        return string.Empty;
    }


    public bool IsProductAvailable(
        ShopProductType type)
    {
        return fetchedProducts.ContainsKey(
            GetProductId(type)
        );
    }


    // =====================================================
    // FINISH
    // =====================================================

    private void FinishPurchase(
        string productId,
        bool success)
    {
        purchaseInProgress = false;

        currentProductId = null;

        currentCoinStartPosition = null;


        PurchaseResolved?.Invoke(
            productId,
            success
        );
    }


    // =====================================================
    // CONNECTION
    // =====================================================

    private void OnStoreDisconnected(
        StoreConnectionFailureDescription
            failure)
    {
        IsInitialized = false;

        Debug.LogError(
            "Store disconnected: " +
            failure
        );
    }
}