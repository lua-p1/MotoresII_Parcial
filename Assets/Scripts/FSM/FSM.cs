using System;
using System.Collections.Generic;
//Maquina de estados generica: guarda los estados por ID, cual es el actual, y se encarga de cambiarlo.
//T es el enum de estados de quien la use (ej: ShooterState), asi la FSM no conoce a ningun enemigo
//y sirve para cualquiera sin modificarla.
public class FSM<T> where T : Enum
{
    private Dictionary<T, IState> _allStates = new Dictionary<T, IState>();
    private IState _currentState;
    //Guarda un estado con su ID (si ya existe uno con ese ID, no hace nada)
    public void AddState(T key, IState value)
    {
        if (_allStates.ContainsKey(key)) return;
        _allStates.Add(key, value);
    }
    //Sale del estado actual (si hay) y entra al nuevo
    public void ChangeState(T key)
    {
        if (!_allStates.ContainsKey(key)) return;
        _currentState?.OnExit();
        _currentState = _allStates[key];
        _currentState.OnEnter();
    }
    //Le delega el frame al estado actual
    public void OnUpdateState()
    {
        _currentState?.OnUpdate();
    }
}
