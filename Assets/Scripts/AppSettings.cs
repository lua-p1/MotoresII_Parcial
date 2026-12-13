using UnityEngine;
//Configuracion global de la app. No va en ninguna escena: Unity llama a Init una sola vez al arrancar,
//antes de cargar la primera escena (RuntimeInitializeOnLoadMethod), y vale para todo el juego.
public static class AppSettings
{
    private const int TargetFps = 60;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
        //Apago el VSync: si esta prendido, Unity puede ignorar el targetFrameRate
        QualitySettings.vSyncCount = 0;
        //En Android, si no se define, Unity limita el juego a 30 FPS para ahorrar bateria
        Application.targetFrameRate = TargetFps;
    }
}