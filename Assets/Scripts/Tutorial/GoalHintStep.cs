using System.Collections;
using UnityEngine;
//Ultimo paso del tutorial: muestra el cartel con el objetivo del nivel (matar 10 enemigos) senalando el contador.
//Cuando el jugador cierra el cartel, prende los spawners y el tutorial termina: desde aca es una partida normal.
public class GoalHintStep : TutorialStep
{
    [SerializeField] private string hintScreen = ScreenNames.TutorialGoalHint;
    [SerializeField] private float showDelay = 1f;
    [Tooltip("Spawners que estan apagados durante el tutorial y se prenden al cerrar el cartel")]
    [SerializeField] private GameObject[] spawners;
    private Coroutine _routine;
    protected override void OnBegin()
    {
        _routine = StartCoroutine(ShowHintRoutine());
    }
    //Espero el delay y a que se pueda mostrar el cartel, lo muestro y espero a que el jugador lo cierre
    private IEnumerator ShowHintRoutine()
    {
        //Primero espero a que se cierre el cartel anterior (el de los corazones) y recien ahi cuento el delay
        yield return new WaitUntil(IsGameFree);
        yield return new WaitForSeconds(showDelay);
        //Vuelvo a chequear por si en ese segundo abrieron la pausa
        yield return new WaitUntil(IsGameFree);
        ScreenManager.Instance.Push(hintScreen);
        yield return new WaitUntil(IsHintClosed);
        ActivateSpawners();
        _routine = null;
        Complete();
    }
    //Los prendo recien con el cartel cerrado: si los prendiera con el cartel abierto no quedarian pausados
    private void ActivateSpawners()
    {
        foreach (GameObject spawner in spawners)
        {
            spawner.SetActive(true);
        }
    }
    //Si el paso se corta antes de que se cierre el cartel (cambio de escena), freno la corrutina
    protected override void OnEnd()
    {
        if (_routine != null)
        {
            StopCoroutine(_routine);
            _routine = null;
        }
    }
}
