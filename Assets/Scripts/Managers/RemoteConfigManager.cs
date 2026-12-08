using System;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.RemoteConfig;
using UnityEngine;
//Valores del juego que se cambian desde Unity Remote Config sin sacar otra version (esta en las 4 escenas).
//Al arrancar, si hay internet, inicializa Unity Services (login anonimo) y baja la config. Si falla o no hay internet,
//cada propiedad devuelve su valor por defecto. Los usan CurrencyManager, StaminaManager y AdsManager.
public class RemoteConfigManager : MonoBehaviour
{
    public struct UserAttributes { }
    public struct AppAttributes { }
    public static int CoinsPerWin => RemoteConfigService.Instance.appConfig.GetInt("coinsPerWin", 100);
    public static float SecondsToRecover => RemoteConfigService.Instance.appConfig.GetFloat("secondsToRecover", 300f);
    public static int AdCompletedReward => RemoteConfigService.Instance.appConfig.GetInt("adCompletedReward", 3);
    public static int AdSkippedReward => RemoteConfigService.Instance.appConfig.GetInt("adSkippedReward", 1);
    public static bool RefundStaminaOnWin => RemoteConfigService.Instance.appConfig.GetBool("refundStaminaOnWin", false);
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
        Debug.Log("Remote Config Fetch Completed");
        Debug.Log(RemoteConfigService.Instance.appConfig.config);
    }
    private void OnDestroy()
    {
        RemoteConfigService.Instance.FetchCompleted -= OnFetchCompleted;
    }
}
