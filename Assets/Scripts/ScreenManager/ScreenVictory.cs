using TMPro;
using UnityEngine;
using UnityEngine.UI;
//Pantalla de victoria: es una ScreenEnd (Restart y Menu) + las monedas ganadas, el boton Claim y el boton Next Level.
//Las monedas se suman al tocar Claim. Hasta reclamarlas, Next Level, Restart y Menu quedan deshabilitados.
//El siguiente nivel es la escena que sigue en el Build Settings. En el ultimo nivel Next Level queda deshabilitado.
public class ScreenVictory : ScreenEnd
{
    [SerializeField] private Button nextLevelButton;
    [SerializeField] private Button claimButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button menuButton;
    [SerializeField] private TMP_Text rewardText;
    //Pasa a true cuando toca Claim (asi no puede reclamar 2 veces)
    private bool _claimed = false;
    //Cada vez que se muestra la pantalla: muestro las monedas ganadas y acomodo los botones
    public override void Activate()
    {
        base.Activate();
        if (rewardText != null) rewardText.text = $"+{RemoteConfigManager.CoinsPerWin} coins";
        UpdateButtons();
    }
    //Suma las monedas y habilita los otros botones. Solo se puede tocar una vez (despues queda gris).
    public void BTN_Claim()
    {
        _claimed = true;
        CurrencyManager.Instance.AddCoins(RemoteConfigManager.CoinsPerWin);
        UpdateButtons();
    }
    //Prende o apaga los botones segun si ya reclamo. Se llama al tocar Claim y en cada Activate
    //(al cerrar un popup de arriba, ej. NoStamina, el ScreenManager vuelve a llamar Activate).
    private void UpdateButtons()
    {
        //Claim: prendido solo si todavia NO reclamo.
        if (_claimed == false)
            claimButton.interactable = true;
        else
            claimButton.interactable = false;
        //Next: solo si ya reclamo Y hay siguiente nivel
        nextLevelButton.interactable = _claimed && SceneLoader.Instance.HasNextScene();
        //Restart y Menu: se habilitan una vez que ya reclamo la recompensa
        restartButton.interactable = _claimed;
        menuButton.interactable = _claimed;
    }
    //Igual que Restart: jugar cuesta 1 de energia
    public void BTN_NextLevel()
    {
        if (!StaminaManager.Instance.UseStamina(1))
        {
            ScreenManager.Instance.Push(ScreenNames.NoStamina);
            return;
        }
        SceneLoader.Instance.LoadNextScene();
    }
}