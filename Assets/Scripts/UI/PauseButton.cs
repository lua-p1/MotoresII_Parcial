using UnityEngine;
//Boton de pausa del HUD (Tutorial, Level1 y Level2). Abre ScreenPause solo si se esta jugando y no esta abierta ya.
public class PauseButton : MonoBehaviour
{
    public void BTN_Pause()
    {
        if (!GameManager.IsPlaying) return;
        if (ScreenManager.Instance.StackContainsType<ScreenPause>()) return;   // ya esta abierta
        ScreenManager.Instance.Push(ScreenNames.Pause);
    }
}