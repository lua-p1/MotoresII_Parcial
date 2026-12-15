public class ScreenStartHint : ScreenBase
{
    private void OnEnable()
    {
        EventManager.SubscribeToEvent(EventType.GameStart, Close);
    }
    private void OnDisable()
    {
        EventManager.UnsubscribeToEvent(EventType.GameStart, Close);
    }
    private void Close(params object[] parameters)
    {
        BTN_Back();
    }
    //Atras no lo cierra: el cartel se cierra solo cuando empieza el juego (GameStart).
    public override void OnBackPressed() { }
}
