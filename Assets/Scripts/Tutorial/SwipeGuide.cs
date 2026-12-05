using System.Collections;
using UnityEngine;
using UnityEngine.UI;
//Mano que muestra como hacer un swipe: aparece, presiona, arrastra dejando una linea y suelta. Se repite en loop.
//Va adentro de una pantalla de hint (por ejemplo TutorialStartHintScreen): arranca sola cuando la pantalla
//se activa y se corta sola cuando la pantalla se desactiva o se destruye (eso lo maneja el ScreenManager).
//Es solo visual: no sabe de pasos ni de eventos.
[RequireComponent(typeof(CanvasGroup))]
public class SwipeGuide : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform hand;
    [SerializeField] private Image handImage;
    [SerializeField] private RectTransform line;
    [Header("Gesture")]
    [SerializeField] private Vector2 from = new Vector2(-250f, -350f);
    [SerializeField] private Vector2 to = new Vector2(250f, -350f);
    [SerializeField] private float startDelay = 1f;
    [Header("Timing")]
    [SerializeField] private float fadeDuration = 0.25f;
    [SerializeField] private float pressDelay = 0.25f;
    [SerializeField] private float dragDuration = 0.8f;
    [SerializeField] private float holdDuration = 0.3f;
    [SerializeField] private float loopDelay = 0.4f;
    private CanvasGroup _canvasGroup;
    private void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
    }
    //Cada vez que la pantalla se activa arranca de cero.
    //Al desactivarse o destruirse, Unity corta la corrutina solo.
    private void OnEnable()
    {
        _canvasGroup.alpha = 0f;
        StartCoroutine(LoopRoutine());
    }
    private IEnumerator LoopRoutine()
    {
        yield return new WaitForSecondsRealtime(startDelay);
        while (true)
        {
            //1) Arranca en from, suelta, invisible y sin linea
            _canvasGroup.alpha = 0f;
            hand.anchoredPosition = from;
            UpdateLine(from, from);
            yield return Fade(0f, 1f);
            yield return new WaitForSecondsRealtime(pressDelay);
            //2) Arrastra hasta to y la linea la sigue
            //SmoothStep: arranca despacio, acelera en el medio y frena al llegar
            float elapsed = 0f;
            while (elapsed < dragDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.SmoothStep(0f, 1f, elapsed / dragDuration);
                Vector2 position = Vector2.Lerp(from, to, t);
                hand.anchoredPosition = position;
                UpdateLine(from, position);
                yield return null;
            }
            yield return new WaitForSecondsRealtime(holdDuration);
            //3) Desaparece y espera para repetir
            yield return Fade(1f, 0f);
            yield return new WaitForSecondsRealtime(loopDelay);
        }
    }
    //Cambia la transparencia de toda la guia (mano + linea) de fromAlpha a toAlpha
    private IEnumerator Fade(float fromAlpha, float toAlpha)
    {
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            _canvasGroup.alpha = Mathf.Lerp(fromAlpha, toAlpha, elapsed / fadeDuration);
            yield return null;
        }
        _canvasGroup.alpha = toAlpha;
    }
    //Estira la linea desde el inicio hasta la mano.
    //La Line tiene el pivot a la izquierda (0, 0.5): se ubica en el inicio, el ancho es la distancia
    //y se rota hacia donde va la mano (Atan2 da el angulo de la direccion).
    private void UpdateLine(Vector2 start, Vector2 end)
    {
        Vector2 delta = end - start;
        line.anchoredPosition = start;
        line.sizeDelta = new Vector2(delta.magnitude, line.sizeDelta.y);
        float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
        line.localRotation = Quaternion.Euler(0f, 0f, angle);
    }
}
