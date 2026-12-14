using UnityEngine;
//Tienda (solo en MainMenu). ShopUI guarda el item elegido con SelectItem y abre ScreenBuyConfirm,
//que lo compra con TryBuy: si el item se puede aplicar y alcanzan las monedas, las gasta (CurrencyManager) y aplica el item.
public class ShopManager : MonoBehaviour
{
    public static ShopManager Instance { get; private set; }
    public ShopItemData SelectedItem { get; private set; }
    public void SelectItem(ShopItemData item)
    {
        SelectedItem = item;
    }
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public bool CanBuy(IShopItem item)
    {
        return item.CanApply() && CurrencyManager.Instance.Coins >= item.Price; 
    }
    public bool TryBuy(IShopItem item)
    {
        if (!CanBuy(item)) return false;
        CurrencyManager.Instance.SpendCoins(item.Price);
        item.Apply();
        EventManager.TriggerEvent(EventType.PurchasedSuccesful);
        return true;
    }
}
