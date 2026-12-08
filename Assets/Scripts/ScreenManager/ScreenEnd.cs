// Pantalla final (Game Over). Se carga desde Resources con el ScreenManager.
public class ScreenEnd : ScreenBase
{
    public void BTN_Restart()
    {
        if (!StaminaManager.Instance.UseStamina(1))
        {
            ScreenManager.Instance.Push(ScreenNames.NoStamina);
            return;
        }
        SceneLoader.Instance.ReloadCurrentScene();
    }
    public void BTN_Menu()
    {
        SceneLoader.Instance.LoadScene(SceneNames.MainMenu);
    }
}