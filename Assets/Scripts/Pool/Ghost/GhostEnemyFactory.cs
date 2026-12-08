using UnityEngine;
//Fabrica de Ghosts: guarda el prefab y el parent, y el padre (Factory) se encarga de instanciar.
public class GhostEnemyFactory : Factory<GhostEnemy>
{
    public GhostEnemyFactory(GhostEnemy prefab, Transform parent)
    {
        _prefab = prefab;
        _parent = parent;
    }
}