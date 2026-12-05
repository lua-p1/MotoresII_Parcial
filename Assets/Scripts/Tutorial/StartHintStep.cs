using UnityEngine;
//Primer paso del tutorial: abre la hint de inicio del tutorial (con la mano que explica el drag).
//La pantalla se maneja sola con el ScreenManager: se cierra con el primer swipe (GameStart)
//y la mano se va con ella. Este paso solo espera ese GameStart para avisarle al manager que termino.
public class StartHintStep : TutorialStep
{
    [Tooltip("Nombre del prefab de la hint en Assets/Resources (ver ScreenNames)")]
    [SerializeField] private string hintScreen = ScreenNames.TutorialStartHint;
    protected override void OnBegin()
    {
        EventManager.SubscribeToEvent(EventType.GameStart, HandleGameStart);
        ScreenManager.Instance.Push(hintScreen);
    }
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