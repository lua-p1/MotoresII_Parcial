using System;
using System.Collections.Generic;
//Sistema de eventos global (estatico): los scripts se comunican sin conocerse entre si.
//Uno se suscribe con SubscribeToEvent, otro dispara con TriggerEvent, y cada uno se desuscribe en su OnDisable.
//EventType son los eventos del juego (al costado, los parametros que manda). Los swipes del Player van aparte como Action.
public enum EventType
{
    GameStart,
    GameOver,
    LevelComplete,
    EnemyKilled,
    EnemyCountChanged,//UI: (int derrotados, int objetivo)
    PlayerHealthChanged, //UI: para los corazones
    PlayerDamaged,
    PlayerJumped,
    StaminaChanged, // UI: (int actual, int max, TimeSpan timer)
    CoinsChanged, // UI: (int monedas)
    PlayerLocked,   //Tutorial: el player se frena y deja de leer swipes
    PlayerUnlocked,  //Tutorial: el player vuelve a leer swipes
    ButtonClicked,
    PlayerAttack,
    PurchasedFailed,
    PurchasedSuccesful,
    EnemyShoot //Sonido: el Tirador (wizard) disparo
}
public static class EventManager
{
    // Los usan los scripts del Player
    #region Player
    public static Action<float> OnSwipeHorizontal;
    public static Action OnSwipeUp;
    public static Action OnSwipeDown;
    #endregion
    public delegate void EventDelegate(params object[] parameters);
    private static readonly Dictionary<EventType, EventDelegate> _events = new Dictionary<EventType, EventDelegate>();
    public static void SubscribeToEvent(EventType eventType, EventDelegate method)
    {
        if (!_events.ContainsKey(eventType))
            _events.Add(eventType, method);
        else
            _events[eventType] += method;
    }
    public static void UnsubscribeToEvent(EventType eventType, EventDelegate method)
    {
        if (!_events.ContainsKey(eventType)) return;
        _events[eventType] -= method;
        if (_events[eventType] == null)
            _events.Remove(eventType);
    }
    public static void TriggerEvent(EventType eventType, params object[] parameters)
    {
        if (_events.TryGetValue(eventType, out EventDelegate _event))
        {
            _event?.Invoke(parameters);
        }
    }
}