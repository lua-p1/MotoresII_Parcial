using System.Collections;
using UnityEngine;
// Abre la pantalla final que corresponde cuando termina el nivel.
// GameOver lo dispara PlayerHealth.Die() y LevelComplete lo dispara LevelManager.CompleteLevel().
// El GameOver espera gameOverDelay segundos antes de abrirse, para que se vea la animacion de muerte del player.
public class EndScreenTrigger : MonoBehaviour
{
    [Header("Delays")]
    [Tooltip("Segundos que espera antes de mostrar el Game Over (para que se vea la animacion de muerte)")]
    [SerializeField] private float gameOverDelay = 1.5f;
    private Coroutine _gameOverCoroutine;
    private void OnEnable()
    {
        EventManager.SubscribeToEvent(EventType.GameOver, ShowGameOver);
        EventManager.SubscribeToEvent(EventType.LevelComplete, ShowVictory);
    }
    private void OnDisable()
    {
        EventManager.UnsubscribeToEvent(EventType.GameOver, ShowGameOver);
        EventManager.UnsubscribeToEvent(EventType.LevelComplete, ShowVictory);
    }
    private void ShowGameOver(params object[] parameters)
    {
        if (_gameOverCoroutine != null) return;
        _gameOverCoroutine = StartCoroutine(ShowGameOverDelayed());
    }
    private IEnumerator ShowGameOverDelayed()
    {
        yield return new WaitForSeconds(gameOverDelay);
        Show(ScreenNames.GameOver);
        _gameOverCoroutine = null;
    }
    private void ShowVictory(params object[] parameters)
    {
        Show(ScreenNames.Victory);
    }
    private void Show(string screenName)
    {
        if (ScreenManager.Instance.StackContainsType<ScreenEnd>()) return;
        ScreenManager.Instance.Push(screenName);
    }
}
