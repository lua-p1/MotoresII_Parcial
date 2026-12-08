using System;
//Observer propio (no el de System): el que escucha. Notify recibe el evento y cada uno decide si reacciona.
//Lo implementan EnemyBase y EnemyView (escuchan al EnemyModel) y TutorialManager (escucha a los TutorialStep).
public interface IObserver<in T> where T : Enum
{
    void Notify(T Actions);
}
