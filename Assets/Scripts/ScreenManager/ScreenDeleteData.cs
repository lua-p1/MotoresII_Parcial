using UnityEngine;
using UnityEngine.SceneManagement;
// Confirmacion para borrar los datos guardados. Se abre desde Opciones.
// Cancelar usa BTN_Back (vuelve a Opciones).
public class ScreenDeleteData : ScreenBase
{
    [SerializeField] private string menuSceneName = "MainMenu";
    public void BTN_ConfirmDelete()
    {
        // El volumen es una opcion del jugador, no progreso: lo guardo antes de borrar
        float volume = VolumeSettings.Load();
        PlayerPrefs.DeleteAll();                                   // monedas, energia, corazon pendiente
        VolumeSettings.Save(volume);
        PlayerPrefs.Save();
        SceneLoader.Instance.LoadScene(menuSceneName);                     // los managers vuelven a cargar desde cero
    }
}
