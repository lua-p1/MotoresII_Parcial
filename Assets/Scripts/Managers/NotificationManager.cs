using System;
using Unity.Notifications.Android;
using UnityEngine;
public class NotificationManager : MonoBehaviour
{
    private const string ChannelId = "game_reminders";
    [Tooltip("Horas sin jugar hasta el recordatorio. Para probar rapido: 0.01 (unos 36 segundos)")]
    //0.01 horas x 60 = 0.6 minutos.
    //0.6 minutos x 60 = 36 segundos.
    [SerializeField] private float reminderHours = 0.01f;
    //Precio del item mas barato de la tienda (Extra Heart). Si cambia su precio en el ScriptableObject, actualizarlo aca.
    private const int MinCoinsToShop = 150;
    private void Start()
    {
        //primero registro el canal.
        RegisterChannel();
        //luego cancelo todas las notificaciones pendientes, para que no se acumulen mientras juego.
        AndroidNotificationCenter.CancelAllNotifications();
        //si nunca se le pidio permiso al usuario para enviar notificaciones, se lo pido (si ya contesto, no lo vuelvo a molestar).
        //UserPermissionToPost: consulta el estado del permiso.
        //PermissionStatus.NotRequested: significa que todavia no se solicito.
        //new PermissionRequest(): crea una solicitud de permiso para que Android le pregunte al usuario si permite las notificaciones.
        if (AndroidNotificationCenter.UserPermissionToPost == PermissionStatus.NotRequested)
            new PermissionRequest();
    }
    //Funciona para registrar el canal de notificaciones
    private void RegisterChannel()
    {
        //estos parametros los ve el usuario en la configuracion de notificaciones del dispositivo Android.
        AndroidNotificationChannel channel = new AndroidNotificationChannel()
        {
            Id = ChannelId,
            Name = "Reminders",
            Importance = Importance.Default,
            Description = "Energy and play reminders",
        };
        // AndroidNotificationCenter.RegisterNotificationChannel -> este metodo me crea el canal de notificaciones en el dispositivo Android, para que pueda enviar notificaciones a traves de el.
        AndroidNotificationCenter.RegisterNotificationChannel(channel);
    }
    //OnApplicationPause(bool paused) es un metodo especial de Unity (Callback) que Unity ejecuta automaticamente cuando cambia el estado de pausa de la aplicacion.
    //paused = true: la aplicacion pasa a segundo plano (por ejemplo, el jugador presiona Home).
    //paused = false: la aplicacion vuelve a primer plano (por ejemplo, el jugador vuelve a abrir la aplicacion).
    private void OnApplicationPause(bool paused)
    {
        if (paused)
            ScheduleNotifications();
        else
            AndroidNotificationCenter.CancelAllNotifications();
    }
    //programo las notificaciones para que se envien en el futuro. Si el jugador no juega durante un tiempo, recibira un recordatorio.
    private void ScheduleNotifications()
    {
        //si la energia no esta llena la notificacion espera hasta que el jugador tenga la energia completa (3/3) para mostrarse. con GetFullStaminaTime();
        if (!StaminaManager.Instance.IsFull())
            Send("Energy full!", "Your energy is full. Come back and play!", StaminaManager.Instance.GetFullStaminaTime(), "icon_small", "icon_large");
        //Recordatorio: si no vuelve en reminderHours horas
        Send("We miss you!", "The enemies are waiting. Come back and play!", DateTime.Now.AddHours(reminderHours), "icon_small", "icon_large", TimeSpan.FromMinutes(1));
        //Tienda: si le alcanzan las monedas para comprar algo, le aviso a la mitad del tiempo del recordatorio
        if (CurrencyManager.Instance.Coins >= MinCoinsToShop)
            Send("Shopping time!", $"You have {CurrencyManager.Instance.Coins} coins. Visit the shop and power up!", DateTime.Now.AddHours(reminderHours / 2), "icon_small", "icon_large", TimeSpan.FromMinutes(1));
    }
    //metodo para crear una notificacion de android. Recibe el titulo, el texto, la hora en que se debe enviar y los iconos (chico y grande).
    //Los iconos son los Identifier cargados en Project Settings > Mobile Notifications. Luego la envio por el canal de notificaciones que cree antes..
    //repeatInterval: si se quiere que la notificacion se repita, se le pasa un TimeSpan con el intervalo de repeticion. Si no, se deja null. -> "?" me deja poner el valor null
    private void Send(string title, string text, DateTime fireTime, string smallIcon, string LargeIcon,TimeSpan? repeatInterval = null)
    {
        AndroidNotification notification = new AndroidNotification()
        {
            Title = title,
            Text = text,
            FireTime = fireTime,
            SmallIcon = smallIcon,
            LargeIcon = LargeIcon,
            RepeatInterval = repeatInterval
        };
        AndroidNotificationCenter.SendNotification(notification, ChannelId);
    }
}
