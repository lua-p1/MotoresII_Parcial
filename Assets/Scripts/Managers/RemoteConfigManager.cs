using System;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.RemoteConfig;
using UnityEngine;
//Valores del juego que se cambian desde Unity Remote Config sin sacar otra version (esta en las 4 escenas).
//Al arrancar, si hay internet, inicializa Unity Services (login anonimo) y baja la config. Si falla o no hay internet,
//cada propiedad devuelve su valor por defecto. Los usan ScreenVictory, StaminaManager, AdsManager, LevelManager, PlayerHealth, los enemigos (PatrolEnemy y GhostEnemy) y sus spawners.
public class RemoteConfigManager : MonoBehaviour
{
    public struct UserAttributes { }
    public struct AppAttributes { }
    public static int CoinsPerWin => RemoteConfigService.Instance.appConfig.GetInt("coinsPerWin", 100);
    public static float SecondsToRecover => RemoteConfigService.Instance.appConfig.GetFloat("secondsToRecover", 60f);
    public static int AdCompletedReward => RemoteConfigService.Instance.appConfig.GetInt("adCompletedReward", 3);
    public static int AdSkippedReward => RemoteConfigService.Instance.appConfig.GetInt("adSkippedReward", 1);
    public static bool RefundStaminaOnWin => RemoteConfigService.Instance.appConfig.GetBool("refundStaminaOnWin", false);
    //Tope de enemigos vivos en pantalla, sumando todos los spawners. El default 20 es el maximo de hoy (no frena nada).
    public static int MaxEnemiesOnScreen => RemoteConfigService.Instance.appConfig.GetInt("maxEnemiesOnScreen", 20);
    //Enemigos a matar para ganar un nivel. La key lleva el nombre de la escena: "enemiesToKillLevel1", "enemiesToKillLevel2".
    //Si esa key no esta en el dashboard (ej: Tutorial), devuelve defaultValue (el valor del Inspector del LevelManager).
    public static int GetEnemiesToKill(string sceneName, int defaultValue) => RemoteConfigService.Instance.appConfig.GetInt("enemiesToKill" + sceneName, defaultValue);
    //Vida maxima del player (en corazones). Si la key no esta, devuelve defaultValue (el valor del Inspector del PlayerHealth).
    //El corazon extra de la tienda se suma aparte, despues.
    public static int GetPlayerMaxHealth(int defaultValue) => RemoteConfigService.Instance.appConfig.GetInt("playerMaxHealth", defaultValue);
    //Segundos que el player queda invencible (titilando) despues de recibir dano. Si la key no esta, devuelve defaultValue (el del Inspector).
    public static float GetPlayerInvincibility(float defaultValue) => RemoteConfigService.Instance.appConfig.GetFloat("playerInvincibilityDuration", defaultValue);
    //Velocidad de los enemigos que patrullan: Slime y Wizard (el Wizard hereda de PatrolEnemy, asi que comparte esta key).
    //Si la key no esta, devuelve defaultValue (el speed del Inspector del prefab).
    public static float GetPatrolEnemySpeed(float defaultValue) => RemoteConfigService.Instance.appConfig.GetFloat("patrolEnemySpeed", defaultValue);
    //Velocidad horizontal promedio del Ghost. Si la key no esta, devuelve defaultValue (el horizontalSpeed del Inspector).
    public static float GetGhostSpeed(float defaultValue) => RemoteConfigService.Instance.appConfig.GetFloat("ghostSpeed", defaultValue);
    private async void Start()
    {
        try
        {
            if (Utilities.CheckForInternetConnection())
            {
                await InitializeRemoteConfig();
            }
            RemoteConfigService.Instance.FetchCompleted += OnFetchCompleted;
            RemoteConfigService.Instance.FetchConfigs(new UserAttributes(), new AppAttributes());
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Remote Config no disponible, se usan los valores por defecto: {e.Message}");
        }
    }
    private async Task InitializeRemoteConfig()
    {
        await UnityServices.InitializeAsync();
        if (!AuthenticationService.Instance.IsSignedIn)
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
    }
    private void OnFetchCompleted(ConfigResponse configResponse)
    {
        Debug.Log(RemoteConfigService.Instance.appConfig.config);
    }
    private void OnDestroy()
    {
        RemoteConfigService.Instance.FetchCompleted -= OnFetchCompleted;
    }
}
