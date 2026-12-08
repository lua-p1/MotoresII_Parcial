using UnityEngine;
using UnityEngine.UI;
//Pantalla de victoria: es una ScreenEnd (Restart, Menu y monedas) + el boton Next Level.
//El siguiente nivel es la escena que sigue en el Build Settings. En el ultimo nivel el boton no aparece.
public class ScreenVictory : ScreenEnd
{
    [SerializeField] private Button nextLevelButton;
    //Cada vez que se muestra la pantalla, prendo o apago el boton segun si hay siguiente nivel
    public override void Activate()
    {
        base.Activate();
        //Cada vez que se muestra la pantalla, habilito o deshabilito el boton segun si hay siguiente nivel
        nextLevelButton.interactable = SceneLoader.Instance.HasNextScene();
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
