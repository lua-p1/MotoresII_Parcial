using UnityEngine;
//Primer paso del tutorial: abre la hint de inicio del tutorial (con la mano que explica el drag).
//La pantalla se maneja sola con el ScreenManager: se cierra con el primer swipe (GameStart)
//y la mano se va con ella. Este paso solo espera ese GameStart para avisarle al manager que termino.
public class StartHintStep : TutorialStep
{
    [SerializeField] private string hintScreen = ScreenNames.TutorialStartHint;
    //suscribo el gameStart(cuando hago el primer swipe) al HandleGameStart
    //pusheo la screen de hint para que aparezca la mano explicando el swipe
    protected override void OnBegin()
    {
        EventManager.SubscribeToEvent(EventType.GameStart, HandleGameStart);
        ScreenManager.Instance.Push(hintScreen);
    }
    //me desuscribo del gameStart para no recibir mas eventos y que no me llame HandleGameStart despues de que este paso termino
    protected override void OnEnd()
    {
        EventManager.UnsubscribeToEvent(EventType.GameStart, HandleGameStart);
    }
    //El primer swipe arranca el juego: la hint se cierra sola y este paso termina
    private void HandleGameStart(params object[] parameters)
    {
        Complete();
    }
}