using TMPro;
using UnityEngine;
//Contador de enemigos del HUD (Tutorial, Level1 y Level2). Escucha EnemyCountChanged (lo manda LevelManager)
//y muestra "derrotados / objetivo", por ejemplo 3 / 10
public class KillCounterUI : MonoBehaviour
{
    [SerializeField] private TMP_Text counterText;
    private void OnEnable()
    {
        EventManager.SubscribeToEvent(EventType.EnemyCountChanged, UpdateCounter);
    }
    private void OnDisable()
    {
        EventManager.UnsubscribeToEvent(EventType.EnemyCountChanged, UpdateCounter);
    }
    private void UpdateCounter(params object[] parameters)
    {
        counterText.text = $"{parameters[0]} / {parameters[1]}";
    }
}
