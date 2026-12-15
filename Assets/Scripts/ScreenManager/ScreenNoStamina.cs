using UnityEngine;
// Popup "Sin energia". Lo pushean ScreenLevelSelect.BTN_PlayLevel() (menu),
// ScreenEnd.BTN_Restart() y ScreenVictory.BTN_NextLevel() (nivel).
// Ofrece ver un anuncio: el premio lo da AdsManager segun si se completo o se salteo.
// Si no hay anuncio listo (sin internet o un celu que no es test device), muestra un aviso y suena el error.
public class ScreenNoStamina : ScreenBase
{
    [SerializeField] private GameObject noAdsText;
    public void BTN_WatchAd()
    {
        //Si hay AdsManager y el anuncio esta listo, se muestra y cierro el popup (el anuncio sale encima)
        if (AdsManager.Instance != null && AdsManager.Instance.ShowAd())
        {
            BTN_Back();
            return;
        }
        //Si no hay anuncio: aviso en pantalla + sonido de error, asi el jugador entiende que paso
        noAdsText.SetActive(true);
        EventManager.TriggerEvent(EventType.ButtonClicked, SoundId.ButtonError);
    }
}
