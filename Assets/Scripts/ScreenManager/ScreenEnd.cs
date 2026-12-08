//Pantalla final del nivel: Restart (cuesta 1 de energia) y Menu. Se usa tal cual para el Game Over
//y es la base de ScreenVictory, que le suma las monedas ganadas y el boton Next Level. Las abre EndScreenTrigger.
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