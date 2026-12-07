using System.Collections;
using UnityEngine;
//Tercer paso del tutorial: bloquea al player y aparece un enemigo enfrente que lo lastima (por quedarse quieto).
//Cuando pierde un corazon, el enemigo desaparece y aparece un cartel senalando los corazones.
//El cartel se cierra solo al apoyar el dedo (ScreenSwipeHint) y el player vuelve a moverse.
public class TakeDamageStep : TutorialStep
{

    [SerializeField] private TutorialEnemySpawner spawner;
    [SerializeField] private string hintScreen = ScreenNames.TutorialHeartsHint;
    [SerializeField] private float spawnDelay = 1f;
    private Coroutine _routine;
    private bool _isLocked;
    protected override void OnBegin()
    {
        _routine = StartCoroutine(SpawnRoutine());
    }
    //Espero el delay y a que se pueda spawnear, bloqueo al player y spawneo el enemigo enfrente
    private IEnumerator SpawnRoutine()
    {
        yield return new WaitForSeconds(spawnDelay);
        yield return new WaitUntil(CanSpawn);
        LockPlayer();
        EventManager.SubscribeToEvent(EventType.PlayerDamaged, HandlePlayerDamaged);
        spawner.SpawnInFrontOfPlayer();
        _routine = null;
    }
    //Solo si se esta jugando, el player esta parado en una plataforma y no esta abierta la pausa
    private bool CanSpawn()
    {
        return GameManager.IsPlaying && spawner.CanSpawn && !ScreenManager.Instance.StackContainsType<ScreenPause>();
    }
    //El enemigo lastimo al player: me desuscribo (solo me importa el primer golpe) y sigo en ShowHintRoutine
    private void HandlePlayerDamaged(params object[] parameters)
    {
        EventManager.UnsubscribeToEvent(EventType.PlayerDamaged, HandlePlayerDamaged);
        _routine = StartCoroutine(ShowHintRoutine());
    }
    //Espero un frame: el golpe llega en el medio del ataque del enemigo, asi que no lo apago mientras esta atacando
    //Despues lo hago desaparecer (para que al despausar no saque otro corazon), abro el cartel y termino el paso
    private IEnumerator ShowHintRoutine()
    {
        yield return null;
        spawner.DespawnCurrent();
        //Si ese golpe lo mato ya esta la pantalla de GameOver: no le pongo el cartel encima
        if (GameManager.IsPlaying)
            ScreenManager.Instance.Push(hintScreen);
        _routine = null;
        Complete();
    }
    //Me desuscribo, desbloqueo al player y freno la corrutina si el paso se corta a mitad
    protected override void OnEnd()
    {
        EventManager.UnsubscribeToEvent(EventType.PlayerDamaged, HandlePlayerDamaged);
        UnlockPlayer();
        if (_routine != null)
        {
            StopCoroutine(_routine);
            _routine = null;
        }
    }
    //Freno al player y dejo de leer swipes (lo escuchan PlayerMovement y PlayerInput)
    private void LockPlayer()
    {
        _isLocked = true;
        EventManager.TriggerEvent(EventType.PlayerLocked);
    }
    //Solo desbloqueo si yo lo bloquee
    private void UnlockPlayer()
    {
        if (!_isLocked) return;
        _isLocked = false;
        EventManager.TriggerEvent(EventType.PlayerUnlocked);
    }
}
