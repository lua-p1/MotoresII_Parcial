using UnityEngine;
public abstract class TutorialStep : MonoBehaviour, IObservable<TutorialEvent>
{
    private ObserverList<TutorialEvent> _observers = new ObserverList<TutorialEvent>();
    //para saber si el paso esta corriendo o ya termino (para no avisar dos veces)
    private bool _isRunning;
    public void Begin()
    {
        if (_isRunning) return;
        _isRunning = true;
        OnBegin();
    }
    protected void Complete()
    {
        if (!_isRunning) return;
        _isRunning = false;
        OnEnd();
        NotifyObservers(TutorialEvent.StepCompleted);
    }
    protected abstract void OnBegin();
    protected virtual void OnEnd() { }
    protected virtual void OnDisable()
    {
        if (!_isRunning) return;
        _isRunning = false;
        OnEnd();
    }
    public void Subscribe(IObserver<TutorialEvent> observer)
    {
        _observers.Subscribe(observer);
    }
    public void Unsubscribe(IObserver<TutorialEvent> observer)
    {
        _observers.Unsubscribe(observer);
    }
    public void NotifyObservers(TutorialEvent action)
    {
        _observers.NotifyObservers(action);
    }
}