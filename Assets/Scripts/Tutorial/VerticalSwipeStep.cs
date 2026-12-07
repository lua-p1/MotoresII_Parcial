using System.Collections;
using UnityEngine;
//Paso del tutorial que ensena el swipe vertical. Se usa dos veces en la escena:
//- swipeUp = true  -> cartel con la mano subiendo, termina cuando swipea arriba (salta)
//- swipeUp = false -> cartel con la mano bajando, termina cuando swipea abajo (baja de la plataforma)
//El cartel pausa el juego y se cierra solo cuando el jugador apoya el dedo (ScreenSwipeHint).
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
    //Espero el delay y a que el player este parado donde el gesto sirve, me suscribo al swipe y muestro el cartel
    private IEnumerator ShowHintRoutine()
    {
        yield return new WaitForSeconds(showDelay);
        yield return new WaitUntil(CanShowHint);
        if (swipeUp)
            EventManager.OnSwipeUp += HandleSwipe;
        else
            EventManager.OnSwipeDown += HandleSwipe;
        ScreenManager.Instance.Push(hintScreen);
        _routine = null;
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
    //El jugador hizo el swipe pedido: este paso termina
    private void HandleSwipe()
    {
        Complete();
    }
    //Me desuscribo de los dos (-= de algo que no esta no hace nada)
    //y freno la corrutina si el paso se corta antes de mostrar el cartel
    protected override void OnEnd()
    {
        EventManager.OnSwipeUp -= HandleSwipe;
        EventManager.OnSwipeDown -= HandleSwipe;
        if (_routine != null)
        {
            StopCoroutine(_routine);
            _routine = null;
        }
    }
}