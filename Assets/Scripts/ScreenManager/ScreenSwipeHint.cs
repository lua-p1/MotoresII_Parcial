using UnityEngine;
using UnityEngine.EventSystems;
//Cartel del tutorial que se cierra apenas el jugador apoya el dedo (antes de que termine el swipe).
//Asi, cuando el swipe termina, el juego ya esta despausado y el player se mueve con ese mismo swipe.
//Si tiene un SwipeGuide adentro, el paso que lo abre le dice hacia que lado mostrar la mano.
public class ScreenSwipeHint : ScreenBase, IPointerDownHandler
{
    [SerializeField] private SwipeGuide swipeGuide;
    private bool _isClosing;
    //1 = la mano va hacia la derecha, -1 = hacia la izquierda
    //Lo llama el step del tutorial, que es el que sabe de que lado quedo el enemigo
    public void SetSwipeDirection(float direction)
    {
        if (swipeGuide != null)
            swipeGuide.SetDirection(direction);
    }
    //El toque lo recibe el Panel (Image con Raycast Target) y el evento sube por la jerarquia hasta aca
    //_isClosing evita cerrar dos veces si apoyan dos dedos en el mismo frame
    public void OnPointerDown(PointerEventData eventData)
    {
        if (_isClosing) return;
        _isClosing = true;
        BTN_Back();
    }
    //Atras no lo cierra: el cartel se cierra tocando la pantalla (asi el jugador hace el swipe que se le pide).
    public override void OnBackPressed() { }
}
