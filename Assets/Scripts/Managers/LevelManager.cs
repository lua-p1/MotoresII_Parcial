using UnityEngine;
//Controla el objetivo del nivel: cuenta los enemigos derrotados y, al llegar al objetivo, avisa que se completo.
//El objetivo sale de Remote Config (key "enemiesToKill" + nombre de la escena). Si no esta, usa targetEnemiesToKill.
//Se comunica solo por eventos (escucha GameStart y EnemyKilled, dispara EnemyCountChanged y LevelComplete).
public class LevelManager : MonoBehaviour
{
    [Header("Objetivo del Nivel")]
    [Tooltip("Enemigos a derrotar si Remote Config no tiene la key de este nivel (ej: Tutorial o sin internet)")]
    [SerializeField] private int targetEnemiesToKill = 60;
    private int _currentEnemiesKilled = 0;
    //El objetivo de esta partida: el de Remote Config o, si no esta, el del Inspector
    private int _targetToKill;
    private void OnEnable()
    {
        EventManager.SubscribeToEvent(EventType.GameStart, HandleGameStart);
        EventManager.SubscribeToEvent(EventType.EnemyKilled, HandleEnemyKilled);
    }
    private void OnDisable()
    {
        EventManager.UnsubscribeToEvent(EventType.GameStart, HandleGameStart);
        EventManager.UnsubscribeToEvent(EventType.EnemyKilled, HandleEnemyKilled);
    }
    private void HandleGameStart(params object[] parameters)
    {
        _currentEnemiesKilled = 0;
        //Leo el objetivo al empezar. Le paso el nombre de la escena (ej: "Level1") para que busque la key de este nivel
        _targetToKill = RemoteConfigManager.GetEnemiesToKill(SceneLoader.Instance.CurrentSceneName, targetEnemiesToKill);
        EventManager.TriggerEvent(EventType.EnemyCountChanged, _currentEnemiesKilled, _targetToKill);
    }
    private void HandleEnemyKilled(params object[] parameters)
    {
        // Ignorar si no estamos en estado de juego
        if (!GameManager.IsPlaying)
            return;
        _currentEnemiesKilled++;
        //Primero actualizo el contador (asi el HUD llega a 10/10) y despues aviso que se gano
        EventManager.TriggerEvent(EventType.EnemyCountChanged, _currentEnemiesKilled, _targetToKill);
        // Comprueba si se alcanzo el objetivo
        if (_currentEnemiesKilled >= _targetToKill)
        {
            CompleteLevel();
        }
    }
    private void CompleteLevel()
    {
        EventManager.TriggerEvent(EventType.LevelComplete);
    }
}