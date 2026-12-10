using System;
using System.Collections;
using UnityEngine;
//Energia para jugar: maximo 3 y cada nivel cuesta 1 (UseStamina). Se recarga 1 cada SecondsToRecover (Remote Config),
//tambien con el juego cerrado: guarda en PlayerPrefs cuanta energia hay y a que hora llega la proxima.
//Avisa los cambios con el evento StaminaChanged (lo escucha StaminaUI). AddStamina lo usan AdsManager y la tienda.
public class StaminaManager : MonoBehaviour
{
    public static StaminaManager Instance { get; private set; }
    private int _maxStamina = 3;
    private int _currentStamina;
    private bool _recharging = false;
    private DateTime _nextStaminaTime;
    private Coroutine _chargeCoroutine;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void OnEnable()
    {
        EventManager.SubscribeToEvent(EventType.LevelComplete, OnLevelComplete);
    }
    private void OnDisable()
    {
        EventManager.UnsubscribeToEvent(EventType.LevelComplete, OnLevelComplete);
    }
    private void Start()
    {
        Load();
        _chargeCoroutine = StartCoroutine(ChargeCoroutine());
        NotifyUI();
    }
    public bool IsFull()
    {
        return _currentStamina >= _maxStamina;
    }
    public bool UseStamina(int amount)
    {
        if (_currentStamina - amount < 0) return false;
        _currentStamina -= amount;
        if (!_recharging && !IsFull())
        {
            _nextStaminaTime = DateTime.Now.AddSeconds(RemoteConfigManager.SecondsToRecover);
            _chargeCoroutine = StartCoroutine(ChargeCoroutine());
        }
        Save();
        NotifyUI();
        return true;
    }
    public void AddStamina(int amount)
    {
        _currentStamina = Mathf.Min(_currentStamina + amount, _maxStamina);
        if (_recharging && IsFull())
        {
            StopCoroutine(_chargeCoroutine);
            _recharging = false;
        }
        Save();     
        NotifyUI();
    }
    private void OnLevelComplete(params object[] parameters)
    {
        if (RemoteConfigManager.RefundStaminaOnWin)
            AddStamina(1);
    }
    private void Save()
    {
        PlayerPrefs.SetInt(SaveKeys.CurrentStamina, _currentStamina);
        PlayerPrefs.SetString(SaveKeys.NextStaminaTime, _nextStaminaTime.ToString());
        PlayerPrefs.Save();
    }
    private void Load()
    {
        _currentStamina = Mathf.Min(PlayerPrefs.GetInt(SaveKeys.CurrentStamina, _maxStamina), _maxStamina);
        var dateTimeString = PlayerPrefs.GetString(SaveKeys.NextStaminaTime);
        if (!string.IsNullOrEmpty(dateTimeString))
            _nextStaminaTime = DateTime.Parse(dateTimeString);
    }
    //Publico: tambien lo llama StaminaUI al prenderse, para mostrar el valor actual si estuvo oculto
    public void NotifyUI()
    {
        TimeSpan timer = _nextStaminaTime - DateTime.Now;
        EventManager.TriggerEvent(EventType.StaminaChanged, _currentStamina, _maxStamina, timer);
    }
    private IEnumerator ChargeCoroutine()
    {
        _recharging = true;
        while (!IsFull())
        {
            DateTime now = DateTime.Now;
            DateTime nextStamina = _nextStaminaTime;
            bool staminaAdded = false;
            while (now > nextStamina)
            {
                if (IsFull()) break;
                staminaAdded = true;
                nextStamina = nextStamina.AddSeconds(RemoteConfigManager.SecondsToRecover);
                _currentStamina++;
            }
            if (staminaAdded)
            {
                _nextStaminaTime = nextStamina;
                Save();
            }
            NotifyUI();
            yield return new WaitForSeconds(1f);
        }
        _recharging = false;
    }
    //devuelve la hora (DateTime) en la que la energia va a estar llena. Si ya esta llena devuelve DateTime.Now
    //Solo calcula: AddSeconds devuelve una fecha nueva y no modifica _nextStaminaTime (la recarga sigue igual)
    public DateTime GetFullStaminaTime()
    {
        if (IsFull()) return DateTime.Now;
        //Caso 0 : si tengo 0 de energia y me faltan 3
        //SecondsToRecover = 300segundos = 5minutos
        //missing = 3
        //_nextStaminaTime supongamos que a las 18:05 es la proxima recarga
        //entonces la energia completa estara a las 18:15, que es 5 minutos * (3-1) = 10minutos despues de la proxima recarga
        //_nextStaminaTime.AddSeconds(RemoteConfigManager.SecondsToRecover * (missing - 1));

        //Caso 1 : si tengo 1 de energia y me faltan 2
        //SecondsToRecover = 300segundos = 5minutos
        //missing = 2
        //_nextStaminaTime supongamos que a las 18:05 es la proxima recarga
        //entonces la energia completa estara a las 18:10, que es 5 minutos * (2-1) = 5minutos despues de la proxima recarga
        //_nextStaminaTime.AddSeconds(RemoteConfigManager.SecondsToRecover * (missing - 1));

        //Caso 2 : si tengo 2 de energia y me faltan 1
        //SecondsToRecover = 300segundos = 5minutos
        //missing = 1
        //_nextStaminaTime supongamos que a las 18:05 es la proxima recarga
        //entonces la energia completa estara a las 18:05, que es 5 minutos * (1-1) = 0
        //_nextStaminaTime.AddSeconds(RemoteConfigManager.SecondsToRecover * (missing - 1));
        int missing = _maxStamina - _currentStamina;
        return _nextStaminaTime.AddSeconds(RemoteConfigManager.SecondsToRecover * (missing - 1));
    }
    public int MaxStamina { get => _maxStamina; }
}
