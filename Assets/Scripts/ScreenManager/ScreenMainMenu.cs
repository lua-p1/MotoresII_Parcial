//No se oculta cuando se abre un popup encima: asi el menu se sigue viendo detras.
//Las pantallas que lo tienen que tapar (Shop, LevelSelect, Options...) usan HidesPreviousScreen.
public class ScreenMainMenu : ScreenBase
{
    //No se oculta cuando se abre un popup encima: asi el menu se sigue viendo detras.
    //Las pantallas que lo tienen que tapar (Shop, LevelSelect, Options...) usan HidesPreviousScreen.
    public override void Deactivate() { }
}
