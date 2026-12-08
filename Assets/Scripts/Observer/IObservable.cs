using System;
//Observer propio (no el de System): el observado. Guarda a sus observers y les avisa con NotifyObservers.
//T es un enum de eventos (EnemyEvent o TutorialEvent). Lo implementan EnemyModel y TutorialStep.
public interface IObservable<T> where T : Enum
{
    void Subscribe(IObserver<T> observer);
    void Unsubscribe(IObserver<T> observer);
    void NotifyObservers(T action);
}
