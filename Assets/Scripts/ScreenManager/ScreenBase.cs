using UnityEngine;
//Base de todas las pantallas que son prefab (menu, popups y carteles del tutorial). Trae lo comun:
//BTN_Back (cierra con Pop), BTN_Screen (abre otra con Push) y Activate/Deactivate/Release (prender, apagar y destruir).
//HidesPreviousScreen: si es true, al abrirse oculta la pantalla de abajo; si es false, se sigue viendo detras.
public class ScreenBase : MonoBehaviour, IScreen
{
    public virtual bool HidesPreviousScreen => false;
    public virtual void BTN_Back()
    {
        ScreenManager.Instance.Pop();
    }
    public virtual void BTN_Screen(string screenToPush)
    {
        ScreenManager.Instance.Push(screenToPush);
    }
    public virtual void Activate()
    {
        gameObject.SetActive(true);
    }
    public virtual void Deactivate()
    {
        gameObject.SetActive(false);
    }
    public virtual void Release()
    {
        Destroy(gameObject);
    }
    //Boton Atras de Android: por defecto cierra la pantalla, igual que el boton Back.
    //Las que no se pueden cerrar asi (Victory, GameOver, carteles del tutorial) o hacen otra cosa (menu) lo sobrescriben.
    public virtual void OnBackPressed()
    {
        BTN_Back();
    }
}