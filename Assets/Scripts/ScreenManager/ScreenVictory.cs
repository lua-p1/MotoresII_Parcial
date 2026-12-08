using TMPro;
using UnityEngine;
using UnityEngine.UI;
//Pantalla de victoria: es una ScreenEnd (Restart y Menu) + las monedas ganadas y el boton Next Level.
//El siguiente nivel es la escena que sigue en el Build Settings. En el ultimo nivel el boton queda deshabilitado.
public class ScreenVictory : ScreenEnd
{
    [SerializeField] private Button nextLevelButton;
    [SerializeField] private TMP_Text rewardText;
    //Cada vez que se muestra la pantalla: habilito o deshabilito el boton segun si hay siguiente nivel
    //y muestro las monedas ganadas
    public override void Activate()
    {
        base.Activate();
        //Cada vez que se muestra la pantalla, habilito o deshabilito el boton segun si hay siguiente nivel
        nextLevelButton.interactable = SceneLoader.Instance.HasNextScene();
        if (rewardText != null) rewardText.text = $"+{RemoteConfigManager.CoinsPerWin} coins";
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
