using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
//Carga las escenas de forma asincronica y muestra una pantalla de carga con una barra mientras tanto.
//Es el unico manager que sobrevive al cambio de escena (DontDestroyOnLoad): asi la pantalla de carga
//sigue visible mientras se destruye la escena vieja y aparece la nueva.
//Hay uno en cada escena para poder dar Play desde cualquiera: si ya hay uno vivo, el nuevo se destruye.
public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance { get; private set; }
    [SerializeField] private CanvasGroup loadingGroup;
    [SerializeField] private Image loadingBar;
    [Tooltip("Tiempo minimo que se ve la pantalla de carga (si la escena carga muy rapido no se llegaria a ver)")]
    [SerializeField] private float minLoadingTime = 1f;
    private bool _isLoading;
    private void Awake()
    {
        //Si ya hay uno vivo (vino de la escena anterior), el que sobra es este: me destruyo yo
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        ShowLoading(false);
    }
    //Lo llaman los botones de las pantallas. Si ya estoy cargando, ignoro el pedido (evita el doble click)
    public void LoadScene(string sceneName)
    {
        if (_isLoading) return;
        StartCoroutine(LoadSceneRoutine(sceneName));
    }
    //Para el boton Reintentar: vuelve a cargar la escena en la que estoy
    public void ReloadCurrentScene()
    {
        LoadScene(SceneManager.GetActiveScene().name);
    }
    private IEnumerator LoadSceneRoutine(string sceneName)
    {
        _isLoading = true;
        ShowLoading(true);
        loadingBar.fillAmount = 0f;
        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        //No dejo que la escena nueva aparezca sola: la activo yo cuando termina de cargar y paso el tiempo minimo
        op.allowSceneActivation = false;
        float timer = 0f;
        //Con allowSceneActivation en false, progress se queda en 0.9 cuando termina de cargar
        while (op.progress < 0.9f || timer < minLoadingTime)
        {
            timer += Time.unscaledDeltaTime;
            //progress / 0.9 lo lleva de 0 a 1. Uso el menor entre la carga y el tiempo para que la barra se llene suave
            loadingBar.fillAmount = Mathf.Min(op.progress / 0.9f, timer / minLoadingTime);
            yield return null;
        }
        loadingBar.fillAmount = 1f;
        //Ahora si: activo la escena nueva y espero a que termine de aparecer
        op.allowSceneActivation = true; //le doy permiso a Unity para cambiar de escena
        while (!op.isDone)//espero a que termine el cambio
            yield return null;
        ShowLoading(false);//recien ahora saco la pantalla negra
        _isLoading = false;//ya se puede volver a cargar otra escena
    }
    //Muestra u oculta la pantalla de carga. Mientras se ve, bloquea los clicks a los botones de atras
    private void ShowLoading(bool show)
    {
        loadingGroup.alpha = show ? 1f : 0f;
        loadingGroup.blocksRaycasts = show;
    }
}
