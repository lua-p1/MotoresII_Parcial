//Pantalla principal del menu: la devuelve MenuScreenRoot y queda como base del stack.
public class ScreenMainMenu : ScreenBase
{
    //No se oculta cuando se abre un popup encima: asi el menu se sigue viendo detras.
    //Las pantallas que lo tienen que tapar (Shop, LevelSelect, Options...) usan HidesPreviousScreen.
    public override void Deactivate() { }
    //Atras en el menu (sin popups abiertos): pregunta si quiere salir del juego, igual que el boton Salir.
    public override void OnBackPressed()
    {
        ScreenManager.Instance.Push(ScreenNames.ExitConfirm);
    }
}
