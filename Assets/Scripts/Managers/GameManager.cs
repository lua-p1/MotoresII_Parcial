using UnityEngine;
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public enum GameState { WaitingToStart, Playing, GameOver, Victory }
    public GameState CurrentState { get; private set; }
    [Tooltip("Si esta activado el nivel arranca solo. En el Tutorial va apagado: arranca con el primer swipe")]
    [SerializeField] private bool autoStart = false;
    // Sin GameManager (ej. probando una escena suelta) se considera que se esta jugando
    public static bool IsPlaying => Instance == null || Instance.CurrentState == GameState.Playing;
    // El nivel ya termino (se gano o se perdio)
    public static bool IsFinished => Instance != null && (Instance.CurrentState == GameState.GameOver || Instance.CurrentState == GameState.Victory);
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void OnEnable()
    {
        EventManager.SubscribeToEvent(EventType.GameOver, GameOver);
        EventManager.SubscribeToEvent(EventType.LevelComplete, Victory);
    }
    void Start()
    {
        CurrentState = GameState.WaitingToStart;
        //En los niveles normales arranca de una; en el Tutorial espera el primer swipe (StartHintStep)
        if (autoStart)
            StartGame();
    }
    public void StartGame()
    {
        if (CurrentState == GameState.Playing) return;
        CurrentState = GameState.Playing;
        EventManager.TriggerEvent(EventType.GameStart);
    }
    private void GameOver(params object[] parameters)
    {
        CurrentState = GameState.GameOver;
    }
    private void Victory(params object[] parameters)
    {
        CurrentState = GameState.Victory;
    }
    private void OnDisable()
    {
        EventManager.UnsubscribeToEvent(EventType.GameOver, GameOver);
        EventManager.UnsubscribeToEvent(EventType.LevelComplete, Victory);
    }
}