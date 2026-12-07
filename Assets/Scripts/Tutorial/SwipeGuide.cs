using System.Collections;
using UnityEngine;
//Animacion de la mano que explica el swipe: aparece, arrastra de from a to dejando una linea, desaparece y repite.
//Es solo visual: no sabe de pasos ni de eventos. Usa tiempo real (unscaled) para no depender del timeScale.
[RequireComponent(typeof(CanvasGroup))]
public class SwipeGuide : MonoBehaviour
{
    [Header("References")]
    //Representa el RectTransform de la mano.
    //los elementos de UI utilizan RectTransform en lugar del Transform tradicional.
    [SerializeField] private RectTransform hand;
    //Es el RectTransform de la linea que acompana el movimiento de la mano.
    [SerializeField] private RectTransform line;
    [Header("Gesture")]
    //desde donde hasta donde va la mano (anchoredPosition: relativo al SwipeGuide, que es el padre de la mano)
    [SerializeField] private Vector2 from = new Vector2(-250f, -350f);
    [SerializeField] private Vector2 to = new Vector2(250f, -350f);
    //Es el tiempo que esperamos antes de comenzar la animacion.
    [SerializeField] private float startDelay = 1f;
    [Header("Timing")]
    //Duracion de aparecer/desaparecer
    [SerializeField] private float fadeDuration = 0.25f;
    //Espera antes de arrastrar
    [SerializeField] private float pressDelay = 0.25f;
    //Duracion del desplazamiento
    [SerializeField] private float dragDuration = 0.8f;
    //Tiempo que permanece al final
    [SerializeField] private float holdDuration = 0.3f;
    //Espera antes de repetir
    [SerializeField] private float loopDelay = 0.4f;
    //Canvas Group para modificar su alpha (transparencia) y hacer fade in/out de la mano y la linea.
    private CanvasGroup _canvasGroup;
    private void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
    }
    //Cada vez que se activa (cuando se pushea la pantalla) arranca invisible y empieza el loop
    private void OnEnable()
    {
        _canvasGroup.alpha = 0f;
        StartCoroutine(LoopRoutine());
    }
    private IEnumerator LoopRoutine()
    {
        //tarda startDelay segundos antes de iniciar la animacion
        yield return new WaitForSecondsRealtime(startDelay);
        while (true)
        {
            _canvasGroup.alpha = 0f;
            //muevo la mano a su posicion inicial.
            hand.anchoredPosition = from;
            //la linea empieza en el punto inicial de la mano y termina en el mismo punto (longitud 0)
            UpdateLine(from, from);
            //le digo que vaya subiendo el alfa
            yield return Fade(0f, 1f);
            //espera antes de arrastrar
            yield return new WaitForSecondsRealtime(pressDelay);
            float elapsed = 0f;
            while (elapsed < dragDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                //SmoothStep: arranca y frena suave en vez de moverse a velocidad constante
                float t = Mathf.SmoothStep(0f, 1f, elapsed / dragDuration);
                //voy cambiando la posicion de la mano desde from hasta to, interpolando con t (0 a 1)
                Vector2 position = Vector2.Lerp(from, to, t);
                hand.anchoredPosition = position;
                UpdateLine(from, position);
                yield return null;
            }
            //cuando llego al final dejo la mano ahi y la linea se queda en su posicion final
            yield return new WaitForSecondsRealtime(holdDuration);
            //hago un fade y vuelvo a empezar
            yield return Fade(1f, 0f);
            yield return new WaitForSecondsRealtime(loopDelay);
        }
    }
    //controla la transparencia.
    //tarda fadeDuration segundos en aparecer/desaparecer (0.25 por defecto, se cambia en el Inspector)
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
    //controla la posicion, longitud y rotacion de la linea que acompana a la mano.
    //Funciona porque la Line tiene pivot (0, 0.5): crece y rota desde su punta izquierda, que queda en start
    private void UpdateLine(Vector2 start, Vector2 end)
    {
        //saco un vector desde donde empieza hasta donde termina (destino - origen)
        Vector2 delta = end - start;
        //la linea se mueve a la posicion de inicio
        line.anchoredPosition = start;
        //Establecer la longitud de la linea
        //en X sera la longitud del vector delta (magnitud)
        //en Y mantengo el grosor que ya tiene la linea (su alto)
        line.sizeDelta = new Vector2(delta.magnitude, line.sizeDelta.y);
        //atan2 es una funcion trigonometrica que calcula el angulo (en radianes) entre el eje x positivo y el punto (x, y)
        //Mathf.Atan2() esta disenada para recibir primero Y y despues X. -> angulo = arctan(Y/X)
        //luego lo paso a grados.
        float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
        //aplico esa rotacion en Z.
        line.localRotation = Quaternion.Euler(0f, 0f, angle);
    }
    //Este metodo sirve para cambiar la direccion del gesto de swipe, haciendo que la mano se mueva de izquierda a derecha o de derecha a izquierda.
    //Mathf.Sign(direction) devuelve 1 si direction es positivo o cero, y -1 si es negativo (con 0 la mano va hacia la derecha)
    //Ejemplo con from.x = -250 y to.x = 250:
    //Caso 1: sign = 1
    //from.x = -Mathf.Abs(-250) * 1  -> from.x = -250
    //to.x   =  Mathf.Abs(250)  * 1  -> to.x   =  250
    //Caso 2: sign = -1
    //from.x = -Mathf.Abs(-250) * -1 -> from.x =  250
    //to.x   =  Mathf.Abs(250)  * -1 -> to.x   = -250
    //Usa Mathf.Abs, asi que da igual el signo que tengan from/to antes (llamarlo dos veces con -1 no lo vuelve a dar vuelta)
    //El loop lee from/to en cada vuelta, por eso cambiarlos en runtime funciona
    public void SetDirection(float direction)
    {
        float sign = Mathf.Sign(direction);
        from.x = -Mathf.Abs(from.x) * sign;
        to.x = Mathf.Abs(to.x) * sign;
    }
}
