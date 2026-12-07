using UnityEngine;
//Encargado de spawnear el Patrol del tutorial. Igual que PatrolEnemySpawner, pero en vez de elegir
//una plataforma y un extremo al azar, lo pone en la plataforma del player, enfrente de el.
//Tiene que estar adentro de Root para que las pantallas pausen al enemigo.
public class TutorialEnemySpawner : MonoBehaviour
{
    [Header("Pool Setup")]
    [SerializeField] private PatrolEnemy patrolPrefab;
    [SerializeField] private int poolSize = 1;
    [Header("Spawn Config")]
    [SerializeField] private float heightOffset = 0.5f;
    [SerializeField] private float edgeMargin = 0.5f;
    [SerializeField] private float distanceToPlayer = 3.5f;
    [Header("Player")]
    [SerializeField] private Transform player;
    private PatrolEnemyService _enemyService;
    private GroundDetector _playerGround;
    private PatrolEnemy _currentEnemy;
    //Solo se puede spawnear si el player esta parado en una plataforma
    public bool CanSpawn => _playerGround != null && _playerGround.CurrentPlatform != null;
    private void Awake()
    {
        _enemyService = new PatrolEnemyService(patrolPrefab, transform, poolSize);
        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag(Tags.Player);
            if (playerObject != null) player = playerObject.transform;
        }
        if (player != null) _playerGround = player.GetComponent<GroundDetector>();
    }
    //Spawnea el Patrol y devuelve de que lado del player quedo: 1 = derecha, -1 = izquierda
    public float SpawnInFrontOfPlayer()
    {
        Bounds bounds = _playerGround.CurrentPlatform.bounds;
        float minX = bounds.min.x + edgeMargin;
        float maxX = bounds.max.x - edgeMargin;
        float spawnY = bounds.max.y + heightOffset;
        //Enfrente = hacia donde mira el player (el signo de su escala en X, igual que WallDetector)
        //sing devuelve simepre un numnero entre -1 y 1, asi que si el player esta mirando hacia la derecha (scale.x > 0) devuelve 1, y si mira hacia la izquierda (scale.x < 0) devuelve -1
        float side = Mathf.Sign(player.localScale.x);
        Vector2 spawnPos = new Vector2(player.position.x + side * distanceToPlayer, spawnY);
        //Si enfrente se sale de la plataforma, probamos del otro lado del player.
        if (!IsOnPlatform(spawnPos, minX, maxX))
        {
            side = -side;
            spawnPos.x = player.position.x + side * distanceToPlayer;
        }
        //Si tampoco entra (plataforma muy chica), lo dejo dentro de la plataforma
        spawnPos.x = Mathf.Clamp(spawnPos.x, minX, maxX);
        //Llamo al Spawn del service, igual que PatrolEnemySpawner:
        //direction -> arranca caminando hacia el player: si quedo a la derecha (1) va a la izquierda (-1)
        //minX y maxX -> patrulla toda la plataforma del player
        _currentEnemy=_enemyService.Spawn(spawnPos, -side, minX, maxX);
        return side;
    }
    //Hace desaparecer al ultimo enemigo que spawnee: vuelve al pool sin contar como kill (no dispara EnemyKilled)
    //Solo si sigue activo: si ya volvio al pool (lo mataron), hacerle Despawn de nuevo lo meteria dos veces en el pool
    public void DespawnCurrent()
    {
        if (_currentEnemy == null || !_currentEnemy.gameObject.activeSelf) return;
        _currentEnemy.Despawn();
        _currentEnemy = null;
    }
    private bool IsOnPlatform(Vector2 position, float minX, float maxX)
    {
        return position.x >= minX && position.x <= maxX;
    }
}
