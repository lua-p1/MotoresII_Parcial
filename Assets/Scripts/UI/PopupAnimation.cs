using System.Collections;
using UnityEngine;
//Animacion de apertura de los popups: cada vez que el objeto se prende, crece de startScale a 1.
//Va en el objeto que se quiere animar (CenterPanel y el panel con los botones de cada popup).
//Usa tiempo real (unscaled), igual que SwipeGuide, para no depender del timeScale.
public class PopupAnimation : MonoBehaviour
{
    [Tooltip("Cuanto dura la animacion, en segundos")]
    [SerializeField] private float duration = 0.2f;
    [Tooltip("Tamano con el que arranca (1 = tamano normal)")]
    [SerializeField] private float startScale = 0.5f;
    //Se llama al abrir el popup y tambien cuando vuelve a prenderse (ej: al cerrar un popup de arriba)
    private void OnEnable()
    {
        StartCoroutine(OpenRoutine());
    }
    private IEnumerator OpenRoutine()
    {
        float timer = 0f;
        while (timer < duration)
        {
            timer += Time.unscaledDeltaTime;
            //t va de 0 a 1. SmoothStep hace que arranque y termine suave
            float t = Mathf.SmoothStep(0f, 1f, timer / duration);
            transform.localScale = Vector3.one * Mathf.Lerp(startScale, 1f, t);
            yield return null;
        }
        //Al final lo dejo exacto en su tamano normal
        transform.localScale = Vector3.one;
    }
}
