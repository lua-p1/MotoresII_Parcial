using TMPro;
using UnityEngine;
//Monedas del HUD (prefab CurrencyHUD, en las 4 escenas). Escucha CoinsChanged (lo manda CurrencyManager) y muestra cuantas hay.
public class CurrencyUI : MonoBehaviour
{
    [SerializeField] private TMP_Text coinsText;
    private void OnEnable()
    {
        EventManager.SubscribeToEvent(EventType.CoinsChanged, UpdateUI);
        //Si estuve oculto (ej. se abrio la tienda) me perdi los avisos: al prenderme pido el valor actual
        if (CurrencyManager.Instance != null)
            CurrencyManager.Instance.NotifyUI();
    }
    private void OnDisable()
    {
        EventManager.UnsubscribeToEvent(EventType.CoinsChanged, UpdateUI);
    }
    private void UpdateUI(params object[] parameters)
    {
        int coins = (int)parameters[0];
        coinsText.text = coins.ToString();
    }
}
