using System;
using System.Collections.Generic;
//Lista de observers reutilizable: la usan EnemyModel y TutorialStep para no repetir Subscribe/Unsubscribe/Notify.
//No deja suscribir dos veces al mismo. NotifyObservers recorre de atras para adelante por si alguno se desuscribe
//mientras recibe el aviso (pasa con TutorialManager al terminar cada paso).
public class ObserverList<T> where T : Enum
{
    private List<IObserver<T>> _observers = new();
    public void Subscribe(IObserver<T> observer)
    {
        if (!_observers.Contains(observer))
            _observers.Add(observer);
    }
    public void Unsubscribe(IObserver<T> observer)
    {
        if (_observers.Contains(observer))
            _observers.Remove(observer);
    }
    public void NotifyObservers(T action)
    {
        for (int i = _observers.Count - 1; i >= 0; i--)
            _observers[i].Notify(action);
    }
}
