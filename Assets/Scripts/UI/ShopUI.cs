using TMPro;
using UnityEngine;
using UnityEngine.UI;
//Tarjeta de un item de la tienda (prefab ShopItem, dentro de ShopScreen). Muestra icono, nombre, descripcion y precio.
//Sin item queda bloqueada (lockedOverlay). Se refresca con CoinsChanged y StaminaChanged (el precio se apaga si no alcanza).
//Buy: si no se puede comprar abre el popup del error; si se puede, lo elige en ShopManager y abre BuyConfirm.
public class ShopUI : MonoBehaviour
{
    [SerializeField] private ShopItemData item;
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private TMP_Text priceText;
    [SerializeField] private Button buyButton;
    [SerializeField] private GameObject lockedOverlay;
    private void OnEnable()
    {
        EventManager.SubscribeToEvent(EventType.CoinsChanged, OnDataChanged);
        EventManager.SubscribeToEvent(EventType.StaminaChanged, OnDataChanged);
        Refresh();
    }
    private void OnDisable()
    {
        EventManager.UnsubscribeToEvent(EventType.CoinsChanged, OnDataChanged);
        EventManager.UnsubscribeToEvent(EventType.StaminaChanged, OnDataChanged);
    }
    private void OnDataChanged(params object[] parameters)
    {
        Refresh();
    }
    public void Buy()
    {
        if (!ShopManager.Instance.CanBuy(item))
        {
            EventManager.TriggerEvent(EventType.PurchasedFailed);
            // Si el item no se puede aplicar, su popup; si no, el problema son las monedas
            string errorScreen = item.CanApply() ? ScreenNames.NoCoins : item.CantApplyScreen;
            ScreenManager.Instance.Push(errorScreen);
            return;
        }
        ShopManager.Instance.SelectItem(item);
        ScreenManager.Instance.Push(ScreenNames.BuyConfirm);
    }
    private void Refresh()
    {
        bool locked = item == null;
        lockedOverlay.SetActive(locked);
        if (locked)
        {
            priceText.text = "-";
            buyButton.interactable = false;
            return;
        }
        iconImage.sprite = item.Icon;
        nameText.text = item.DisplayName;
        descriptionText.text = item.Description;
        priceText.text = item.Price.ToString();
        buyButton.interactable = true;
        priceText.alpha = ShopManager.Instance.CanBuy(item) ? 1f : 0.4f;
    }
}
