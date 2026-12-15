//Lo que tiene que saber hacer cualquier pantalla del stack del ScreenManager (ScreenBase y ScreenGameplay)
public interface IScreen
{
    void Activate();
    void Deactivate();
    void Release();
    //Que hace la pantalla cuando tocan el boton Atras de Android (lo llama el ScreenManager en la de arriba de todo)
    void OnBackPressed();
}
