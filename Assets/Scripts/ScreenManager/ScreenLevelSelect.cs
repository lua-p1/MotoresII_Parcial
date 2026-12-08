// Selector de niveles. Se abre desde el boton Jugar del menu con BTN_Screen("LevelSelectScreen"); Volver usa BTN_Back.
// Cada boton (Tutorial, Level1, Level2) llama a BTN_PlayLevel con el nombre de su escena: jugar cuesta 1 de energia.
public class ScreenLevelSelect : ScreenBase
{
    public override bool HidesPreviousScreen => true;
    public void BTN_PlayLevel(string sceneName)
    {
        if (!StaminaManager.Instance.UseStamina(1))
        {
            ScreenManager.Instance.Push(ScreenNames.NoStamina);
            return;
        }
        SceneLoader.Instance.LoadScene(sceneName);
    }
}
