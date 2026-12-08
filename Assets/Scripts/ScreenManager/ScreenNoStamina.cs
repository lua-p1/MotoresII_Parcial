// Popup "Sin energia". Lo pushean ScreenLevelSelect.BTN_PlayLevel() (menu),
// ScreenEnd.BTN_Restart() y ScreenVictory.BTN_NextLevel() (nivel).
// Ofrece ver un anuncio: el premio lo da AdsManager segun si se completo o se salteo.
public class ScreenNoStamina : ScreenBase
{
    public void BTN_WatchAd()
    {
        if (AdsManager.Instance == null) return;   // por si la escena no tiene AdsManager
        if (AdsManager.Instance.ShowAd())
            BTN_Back();                            // cierra el popup; el anuncio se muestra encima
    }
}
