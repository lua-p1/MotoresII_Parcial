using System.Collections;
using UnityEngine;
using Unity.Services.LevelPlay;
// FLUJO DE LOS ANUNCIOS:
// 1. ScreenNoStamina llama a AdsManager.Instance.ShowAd().
// 2. ShowAd() comprueba si el anuncio existe y esta listo (si no, devuelve false y no pasa nada).
// 3. Reinicia _watchedFull en false.
// 4. _rewardedAd.ShowAd() solicita a LevelPlay mostrar el anuncio.
// 5. Si el jugador lo ve completo, LevelPlay dispara OnAdRewarded y _watchedFull pasa a true.
// 6. Cuando el jugador cierra el anuncio, LevelPlay dispara OnAdClosed.
// 7. OnAdClosed inicia la corrutina GiveRewardRoutine().
// 8. GiveRewardRoutine() espera 0.5 segundos (por si OnAdRewarded llega despues de OnAdClosed).
// 9. Comprueba _watchedFull: si es true da AdCompletedReward (3), si no AdSkippedReward (1). Salen de Remote Config.
// 10. Agrega la stamina correspondiente mediante StaminaManager.
// 11. Solicita cargar otro anuncio para la proxima vez.
public class AdsManager : MonoBehaviour
{
    public static AdsManager Instance { get; private set; }
    //_appKey: identifica la aplicacion.
    [SerializeField] private string _appKey = "29d895335";
    [Header("Rewarded Ad")]
    //_rewardedAdUnitId: identifica el anuncio a utilizar.
    [SerializeField] private string _rewardedAdUnitId = "dhhgxq59ceddd3be";
    //Esta variable almacena una instancia de LevelPlayRewardedAd. 
    //Es decir, representa el anuncio Rewarded.
    private LevelPlayRewardedAd _rewardedAd;
    private static bool _initialized; 
    private bool _watchedFull;
    [Header("Banner Ad")]
    //_bannerAdUnitId: identifica el anuncio Banner (BannerAdd en el dashboard)
    [SerializeField] private string _bannerAdUnitId = "t6kcrtg89io6wqri";
    // BANNER: si _showBanner esta tildado (solo MainMenu), se crea despues de Init y se ve abajo. Sin recompensa.
    [SerializeField] private bool _showBanner = false;
    private LevelPlayBannerAd _bannerAd;
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }
    private void Start()
    {
        //Si LevelPlay ya se inicializo (en otra escena), no lo vuelvo a inicializar:
        //creo y cargo el anuncio Rewarded directo. Si no, me suscribo a los eventos y llamo a Init.
        if (_initialized)
        {
            InitializeRewardedAd();
            InitializeBannerAd();
            return;
        }
        LevelPlay.OnInitSuccess += LevelPlay_OnInitSuccess;
        LevelPlay.OnInitFailed += LevelPlay_OnInitFailed;
        //Plataforma donde se ejecuta el juego.
#if UNITY_EDITOR
        //---- EDITOR ----
        LevelPlay.Init("editor");
#elif UNITY_ANDROID
        //---- CELULAR ----
    //Esto corre solo si se cumplen las 2: es Android (no Editor) Y la build tiene tildado Development Build.
    #if DEVELOPMENT_BUILD
            //SetMetaData le pasa una opcion al SDK en formato clave -> valor.
            //Clave "is_test_suite" = el panel de pruebas; valor "enable" = activarlo.
            //En resumen habilito el modo de pruebas de los anuncios (is_test_suite = enable).
            //Tiene que ir ANTES de Init: aca lo HABILITO y en OnInitSuccess lo ABRO con LaunchTestSuite.
            LevelPlay.SetMetaData("is_test_suite", "enable");
    #endif //// Fin de DEVELOPMENT_BUILD
        //En Android esto se ejecuta SIEMPRE (build de prueba o normal): esta afuera del #if DEVELOPMENT_BUILD.
        //Lo unico que cambia entre las dos builds es si antes se habilito el panel de pruebas.
        LevelPlay.Init(_appKey);
#endif //UNITY_EDITOR / UNITY_ANDROID
    }
    #region Initialization Callbacks
    //Metodo por si inicializa correctamente LevelPlay. Crea y carga el anuncio Rewarded.
    private void LevelPlay_OnInitSuccess(LevelPlayConfiguration obj)
    {
        //si inicializo correctamente, creo y cargo el anuncio Rewarded
        Debug.Log("LevelPlay initialized successfully");
#if UNITY_ANDROID && DEVELOPMENT_BUILD
        //Abro el panel de pruebas de LevelPlay para poder testear los anuncios.
        LevelPlay.LaunchTestSuite();
#endif
        _initialized = true;
        InitializeRewardedAd();
        InitializeBannerAd();
    }
    //Metodo por si falla la inicializacion de LevelPlay. Solo loguea el error.
    private void LevelPlay_OnInitFailed(LevelPlayInitError obj)
    {
        Debug.Log("Failed to initialize LevelPlay");
    }
#endregion
    //Este metodo es el encargado de crear y preparar el anuncio.
    private void InitializeRewardedAd()
    {
        //creo el anuncio Rewarded, dependiendo de la plataforma. En editor uso un id cualquiera, en Android uso el que se seteo en el inspector.
#if UNITY_EDITOR
        _rewardedAd = new LevelPlayRewardedAd("editor");
#elif UNITY_ANDROID
        _rewardedAd = new LevelPlayRewardedAd(_rewardedAdUnitId);
#endif
        //Se cargo correctamente.
        _rewardedAd.OnAdLoaded += RewardedAd_OnAdLoaded;
        //Fallo la carga.
        _rewardedAd.OnAdLoadFailed += _rewardedAd_OnAdLoadFailed;
        //Fallo al intentar mostrarse.
        _rewardedAd.OnAdDisplayFailed += _rewardedAd_OnAdDisplayFailed;
        //El jugador cerro el anuncio.
        _rewardedAd.OnAdClosed += _rewardedAd_OnAdClosed;
        //El jugador vio el anuncio completo.
        _rewardedAd.OnAdRewarded += _rewardedAd_OnAdRewarded;
        //cargo el anuncio.
        _rewardedAd.LoadAd();
    }
    #region Rewarded Callbacks
    //se cargo bien
    private void RewardedAd_OnAdLoaded(LevelPlayAdInfo info)
    {
        Debug.Log("Rewarded ad loaded successfully");
    }
    //la carga fallo por algo
    private void _rewardedAd_OnAdLoadFailed(LevelPlayAdError obj)
    {
        Debug.Log("Failed to load rewarded ad: " + obj.ErrorMessage);
    }
    //fallo al intentar mostrarse entonces intento recargarlo
    private void _rewardedAd_OnAdDisplayFailed(LevelPlayAdInfo info, LevelPlayAdError error)
    {
        Debug.Log("Failed to show rewarded ad: " + error.ErrorMessage);
        _rewardedAd.LoadAd();
    }
    //cerro el anuncio: arranco la corrutina que da el premio
    private void _rewardedAd_OnAdClosed(LevelPlayAdInfo info)
    {
        Debug.Log("Rewarded ad closed");
        StartCoroutine(GiveRewardRoutine());
    }
    //Lo llama LevelPlay solo cuando el jugador vio el anuncio completo.
    //Si lo cierra a la mitad, no se llama: _watchedFull queda en false y al cerrar le doy 1.
    //Que se pueda cerrar a la mitad depende del anuncio: la red decide si la X sale antes o recien al final.
    //(En el Editor se llama siempre, aunque lo cierres a la mitad: por eso ahi siempre da 3).
    //Aca solo anoto que lo vio entero: el premio lo doy al cerrar (GiveRewardRoutine).
    private void _rewardedAd_OnAdRewarded(LevelPlayAdInfo arg1, LevelPlayReward arg2)
    {
        Debug.Log("Rewarded ad watched successfully");
        _watchedFull = true;   //lo vio entero: al cerrar le doy 3
    }
    #endregion
    private IEnumerator GiveRewardRoutine()
    {
        //Espero por si OnAdRewarded llega despues de OnAdClosed (en el Editor llega despues)
        yield return new WaitForSecondsRealtime(0.5f);
        //le doy la recompensa correspondiente segun si lo vio entero o no
        int reward = _watchedFull ? RemoteConfigManager.AdCompletedReward : RemoteConfigManager.AdSkippedReward;
        StaminaManager.Instance.AddStamina(reward);
        //cargo otro anuncio para la proxima vez que se quiera mostrar
        _rewardedAd.LoadAd();
    }
    #region Banner Callbacks
    //Crea y carga el Banner, solo si esta escena lo pide (_showBanner tildado en el Inspector: solo MainMenu).
    //LevelPlay lo pone abajo al centro (320x50) y lo muestra solo apenas carga: no hace falta llamar a ShowAd.
    private void InitializeBannerAd()
    {
        if (!_showBanner) return;
#if UNITY_EDITOR
        _bannerAd = new LevelPlayBannerAd("editor");
#elif UNITY_ANDROID
        _bannerAd = new LevelPlayBannerAd(_bannerAdUnitId);
#endif
        _bannerAd.OnAdLoaded += BannerAd_OnAdLoaded;
        _bannerAd.OnAdLoadFailed += BannerAd_OnAdLoadFailed;
        _bannerAd.LoadAd();
    }
    //se cargo bien (y ya se esta mostrando)
    private void BannerAd_OnAdLoaded(LevelPlayAdInfo info)
    {
        Debug.Log("Banner ad loaded successfully");
    }
    //la carga fallo por algo
    private void BannerAd_OnAdLoadFailed(LevelPlayAdError error)
    {
        Debug.Log("Failed to load banner ad: " + error.ErrorMessage);
    }
    #endregion
    public bool ShowAd()
    {
        if (_rewardedAd == null || !_rewardedAd.IsAdReady()) return false;
        //Reiniciamos el estado antes de mostrar un nuevo anuncio.
        _watchedFull = false;
        //Solicita mostrar el anuncio.
        _rewardedAd.ShowAd();
        return true;
    }
    //Me desuscribo de los eventos de LevelPlay y destruyo el anuncio Rewarded para liberar recursos.
    private void OnDestroy()
    {
        LevelPlay.OnInitSuccess -= LevelPlay_OnInitSuccess;
        LevelPlay.OnInitFailed -= LevelPlay_OnInitFailed;
        if (_rewardedAd != null)
            _rewardedAd.DestroyAd();
        //Destruyo el banner: asi desaparece al salir del menu
        if (_bannerAd != null)
            _bannerAd.DestroyAd();
    }
}