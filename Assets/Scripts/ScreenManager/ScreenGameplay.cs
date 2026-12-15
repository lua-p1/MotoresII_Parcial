using System.Collections.Generic;
using UnityEngine;
//Pantalla base de los niveles: la crea GameplayScreenRoot con Root. No es MonoBehaviour porque no tiene nada que mostrar.
//Cuando se abre algo encima (Deactivate) pausa todo lo IPauseable dentro de Root (enemigos, spawners, balas, sonido)
//y cuando se cierra (Activate) lo reanuda
public class ScreenGameplay : IScreen
{
    private Transform _root;
    private List<IPauseable> _pauseables;
    public ScreenGameplay(Transform root)
    {
        _root = root;
        _pauseables = new List<IPauseable>();
    }
    public void Deactivate()
    {
        foreach (MonoBehaviour behaviour in _root.GetComponentsInChildren<MonoBehaviour>())
        {
            if (behaviour is IPauseable pauseable)
            {
                if (!_pauseables.Contains(pauseable))
                {
                    _pauseables.Add(pauseable);
                    pauseable.Pause();
                }
            }
        }
    }
    public void Activate()
    {
        foreach (var pauseable in _pauseables)
        {
            pauseable?.Resume();
        }
        _pauseables.Clear();
    }
    // Nunca se llama: ScreenGameplay es la base del stack y Pop() no la saca (Count == 1).
    // Esta escrito porque IScreen lo exige.
    public void Release()
    {
        _pauseables.Clear();
        GameObject.Destroy(_root.gameObject);
    }
    //Boton Atras mientras se juega: abre la pausa (igual que el PauseButton del HUD).
    //Si no se esta jugando (antes de empezar o ya termino) no hace nada.
    public void OnBackPressed()
    {
        if (!GameManager.IsPlaying) return;
        ScreenManager.Instance.Push(ScreenNames.Pause);
    }
}
