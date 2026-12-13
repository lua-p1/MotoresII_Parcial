using System;
using TMPro;
using UnityEngine;
//Energia del HUD (prefab StaminaHUD, en MainMenu). Escucha StaminaChanged (lo manda StaminaManager)
//y muestra "actual/maximo" y cuanto falta para la proxima energia (mm:ss), o "Full" si esta llena.
public class StaminaUI : MonoBehaviour
{
    [SerializeField] private TMP_Text staminaText;
    [SerializeField] private TMP_Text timerText;
    private void OnEnable()
    {
        EventManager.SubscribeToEvent(EventType.StaminaChanged, UpdateUI);
        //Si estuve oculto (ej. se abrio la tienda) me perdi los avisos: al prenderme pido el valor actual
        if (StaminaManager.Instance != null)
            StaminaManager.Instance.NotifyUI();
    }
    private void OnDisable()
    {
        EventManager.UnsubscribeToEvent(EventType.StaminaChanged, UpdateUI);
    }
    private void UpdateUI(params object[] parameters)
    {
        int currentStamina = (int)parameters[0];
        int maxStamina = (int)parameters[1];
        TimeSpan timer = (TimeSpan)parameters[2];
        staminaText.text = currentStamina + "/" + maxStamina;
        if (currentStamina >= maxStamina)
        {
            timerText.text = "Full";
            return;
        }
        timerText.text = timer.Minutes.ToString("00") + ":" + timer.Seconds.ToString("00");
    }
}
