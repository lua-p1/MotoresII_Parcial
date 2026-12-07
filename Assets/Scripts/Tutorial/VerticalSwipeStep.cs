using System.Collections;
using UnityEngine;
//Paso del tutorial que ensena el swipe vertical. Se usa dos veces en la escena:
//- swipeUp = true  -> cartel con la mano subiendo (saltar). Sale cuando el player esta parado en una plataforma.
//- swipeUp = false -> cartel con la mano bajando (bajar). Sale cuando esta parado en una plataforma que se puede atravesar.
//El cartel pausa el juego y se cierra con cualquier toque (ScreenSwipeHint). Cuando se cierra, el paso termina
//haga el swipe que haga el jugador (ese mismo swipe le llega al player y lo mueve).
public class VerticalSwipeStep : TutorialStep
{
    [Tooltip("true = swipe arriba (saltar), false = swipe abajo (bajar de la plataforma)")]
    [SerializeField] private bool swipeUp = true;
    [SerializeField] private string hintScreen = ScreenNames.TutorialJumpHint;
    [SerializeField] private float showDelay = 1f;
    //Se arrastra el Player: Unity agarra su GroundDetector
    [SerializeField] private GroundDetector playerGround;
    private Coroutine _routine;
    protected override void OnBegin()
    {
        _routine = StartCoroutine(ShowHintRoutine());
    }
    //Espero el delay y a que el player este parado donde el gesto sirve, muestro el cartel y espero a que lo cierre
    private IEnumerator ShowHintRoutine()
    {
        yield return new WaitForSeconds(showDelay);
        yield return new WaitUntil(CanShowHint);
        ScreenManager.Instance.Push(hintScreen);
        yield return new WaitUntil(IsHintClosed);
        _routine = null;
        Complete();
    }
    //Solo si se esta jugando, no hay pausa ni otro cartel abierto y el player esta parado en una plataforma
    //Para bajar, ademas, la plataforma se tiene que poder atravesar
    private bool CanShowHint()
    {
        if (!GameManager.IsPlaying) return false;
        if (ScreenManager.Instance.StackContainsType<ScreenPause>()) return false;
        if (ScreenManager.Instance.StackContainsType<ScreenSwipeHint>()) return false;
        if (!playerGround.IsGrounded) return false;
        return swipeUp || CanDrop();
    }
    //Misma condicion que PlayerMovement.AttemptDrop: el piso SolidGround no se puede atravesar
    private bool CanDrop()
    {
        return playerGround.CurrentPlatform != null && !playerGround.CurrentPlatform.CompareTag(Tags.SolidGround);
    }
    //El cartel se cierra solo al apoyar el dedo (ScreenSwipeHint): cuando ya no esta en el stack, se cerro
    private bool IsHintClosed()
    {
        return !ScreenManager.Instance.StackContainsType<ScreenSwipeHint>();
    }
    //Si el paso se corta antes de que se cierre el cartel (cambio de escena), freno la corrutina
    protected override void OnEnd()
    {
        if (_routine != null)
        {
            StopCoroutine(_routine);
            _routine = null;
        }
    }
}