using UnityEngine;
//Factory generica: instancia el prefab adentro del parent. Los hijos (PatrolEnemyFactory, GhostEnemyFactory,
//ShooterEnemyFactory y ProjectileFactory) solo le cargan su prefab y su parent en el constructor.
public class Factory<T> where T : MonoBehaviour
{
    protected T _prefab = null;
    protected Transform _parent = null;
    public virtual T CreateObject()
    {
        return Object.Instantiate(_prefab, _parent);
    }
}
