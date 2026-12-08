using UnityEngine;
//Fabrica de Patrols: guarda el prefab y el parent, y el padre (Factory) se encarga de instanciar.
public class PatrolEnemyFactory : Factory<PatrolEnemy>
{
    public PatrolEnemyFactory(PatrolEnemy prefab, Transform parent)
    {
        _prefab = prefab;
        _parent = parent;
    }
}
