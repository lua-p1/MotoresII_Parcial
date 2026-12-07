using UnityEngine;
//Base de todos los pasos del tutorial (Template Method + Observable).
//Cada paso hijo implementa OnBegin (que muestra / que espera) y llama a Complete() cuando se cumple su condicion.
//Complete notifica StepCompleted y el TutorialManager pasa al siguiente paso.
public abstract class TutorialStep : MonoBehaviour, IObservable<TutorialEvent>
{
    private ObserverList<TutorialEvent> _observers = new ObserverList<TutorialEvent>();
    //para saber si el paso esta corriendo o ya termino (para no avisar dos veces)
    private bool _isRunning;
    //Lo llama el TutorialManager cuando le toca a este paso
    public void Begin()
    {
        if (_isRunning) return;
        _isRunning = true;
        OnBegin();
    }
    //se encarga de finalizar un paso del tutorial: llama a OnEnd y notifica a los observadores (TutorialManager) que el paso termino
    protected void Complete()
    {
        if (!_isRunning) return;
        _isRunning = false;
        OnEnd();
        NotifyObservers(TutorialEvent.StepCompleted);
    }
    //Lo implementa cada paso: que muestra y a que eventos se suscribe
    protected abstract void OnBegin();
    //Limpieza del paso (desuscribirse de eventos). Por defecto no hace nada
    protected virtual void OnEnd() { }
    //Si el paso se corta a mitad (cambio de escena, objeto desactivado) limpia igual,
    //pero NO notifica StepCompleted porque el paso no se cumplio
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