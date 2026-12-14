using UnityEngine;
using UnityEngine.UI;
//Sonido de un boton: va en el mismo GameObject que el Button.
//Al arrancar se suma al OnClick del Button (no reemplaza lo que ya tenia, ej. BTN_Back, se agrega).
//Al hacer click avisa por EventManager (ButtonClicked) con el sonido elegido, y el SoundManager de la escena lo reproduce.
//En el Inspector se elige cual suena: ButtonClick por defecto, ButtonBack para Volver/Cancelar.
[RequireComponent(typeof(Button))]
public class ButtonSound : MonoBehaviour
{
    [SerializeField] private SoundId sound = SoundId.ButtonClick;
    private void Awake()
    {
        //Busco el Button de este mismo GameObject y me sumo a su lista de OnClick
        GetComponent<Button>().onClick.AddListener(PlaySound);
    }
    private void PlaySound()
    {
        EventManager.TriggerEvent(EventType.ButtonClicked, sound);
    }
}