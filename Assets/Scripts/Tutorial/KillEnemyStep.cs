using System.Collections;
using UnityEngine;
//Segundo paso del tutorial: aparece un enemigo enfrente del player y un cartel (con la mano) que le indica hacer swipe hacia el.
//El cartel pausa el juego y se cierra solo cuando el jugador apoya el dedo (ScreenSwipeHint).
//Este paso termina cuando el player mata al enemigo (EnemyKilled).
public class KillEnemyStep : TutorialStep
{
    [SerializeField] private TutorialEnemySpawner spawner;
    [SerializeField] private string hintScreen = ScreenNames.TutorialKillHint;
    [SerializeField] private float spawnDelay = 1f;
    private Coroutine _spawnRoutine;
    protected override void OnBegin()
    {
        _spawnRoutine = StartCoroutine(SpawnRoutine());
    }
    //Espero el delay y a que se pueda mostrar el cartel, spawneo el enemigo y pusheo el cartel apuntando hacia el
    private IEnumerator SpawnRoutine()
    {
        yield return new WaitForSeconds(spawnDelay);
        yield return new WaitUntil(CanShowHint);
        float side = spawner.SpawnInFrontOfPlayer();
        EventManager.SubscribeToEvent(EventType.EnemyKilled, HandleEnemyKilled);
        ShowHint(side);
        _spawnRoutine = null;
    }
    //Solo si se esta jugando, el player esta parado en una plataforma y no esta abierta la pausa
    private bool CanShowHint()
    {
        return GameManager.IsPlaying && spawner.CanSpawn && !ScreenManager.Instance.StackContainsType<ScreenPause>();
    }
    //Instancio el cartel yo (en vez de Push(string)) para poder decirle hacia que lado va la mano antes de mostrarlo
    private void ShowHint(float side)
    {
        ScreenSwipeHint hint = Instantiate(Resources.Load<ScreenSwipeHint>(hintScreen));
        hint.SetSwipeDirection(side);
        ScreenManager.Instance.Push(hint);
    }
    //Me desuscribo de EnemyKilled y freno la corrutina si el paso se corta antes de spawnear
    protected override void OnEnd()
    {
        EventManager.UnsubscribeToEvent(EventType.EnemyKilled, HandleEnemyKilled);
        if (_spawnRoutine != null)
        {
            StopCoroutine(_spawnRoutine);
            _spawnRoutine = null;
        }
    }
    //El player mato al enemigo del tutorial: este paso termina
    private void HandleEnemyKilled(params object[] parameters)
    {
        Complete();
    }
}
