using UnityEngine;
//Enemigo Patrol que hereda de EnemyBase
//La velocidad viene de Remote Config (patrolEnemySpeed); si no hay, usa la del Inspector.
public class PatrolEnemy : EnemyBase
{
    [Header("Patrol Movement Config")]
    [SerializeField] private float speed = 2f;
    //Metodo propio para inicializarlo que le cargo la estrategia de Movimiento y lo reinicio(todos los enemigos se reinician iguales con el metodo del padre)
    //Este metodo se llama en PatrolEnemyService 
    public void Initialize(Vector2 spawnPos, float initialDirection, float minX, float maxX)
    {
        //Remote Config: si no hay internet o la key no esta, queda el speed del Inspector.
        //Se lee en cada spawn (no en Awake), asi usa el valor aunque la config llegue un poco tarde.
        float currentSpeed = RemoteConfigManager.GetPatrolEnemySpeed(speed);
        IMovementEnemy movement = new PatrolMovement(transform, initialDirection, minX, maxX, currentSpeed);
        ResetEnemy(spawnPos, movement);
    }
}
