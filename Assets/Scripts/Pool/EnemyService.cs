//Base de los servicios de enemigos: une el Pool con el Factory. A cada enemigo que crea le pasa el callback
//para volver solo al pool. ActiveCount cuenta los vivos (los spawners lo usan para respetar maxAliveEnemies).
//Los hijos (PatrolEnemyService, GhostEnemyService y ShooterEnemyService) agregan su Spawn con sus propios parametros.
public abstract class EnemyService<T> where T : EnemyBase
{
    private Pool<T> _pool;
    private Factory<T> _factory;
    public int ActiveCount { get; private set; }
    protected EnemyService(Factory<T> factory, int size)
    {
        _factory = factory;
        _pool = new Pool<T>(CreateEnemy, TurnOn, TurnOff, size);
    }
    private T CreateEnemy()
    {
        T enemy = _factory.CreateObject();
        enemy.SetReturnToPoolCallback(e => ReturnToPool((T)e));
        return enemy;
    }
    protected T GetFromPool()
    {
        ActiveCount++;
        return _pool.GetObject();
    }
    private void TurnOn(T enemy)
    {
        enemy.gameObject.SetActive(true);
    }
    private void TurnOff(T enemy)
    {
        enemy.gameObject.SetActive(false);
    }
    private void ReturnToPool(T enemy)
    {
        ActiveCount--;
        _pool.ReturnObject(enemy);
    }
}
