using System;
using System.Collections;
using UnityEngine;
//Vida del player: recibe dano (IDamageable), queda invencible un rato despues de cada golpe y dispara GameOver al llegar a 0.
//La vida maxima y el tiempo de invencibilidad vienen de Remote Config (si no hay, quedan los del Inspector).
public class PlayerHealth : MonoBehaviour, IDamageable
{
    [Header("Health Config")]
    [SerializeField] private float maxHealth = 5f;
    [SerializeField] private float invincibilityDuration = 0.8f;

    [Header("References")]
    [SerializeField] private GameObject knifeObject;

    public float CurrentHealth { get; private set; }
    public float MaxHealth => maxHealth;
    public bool IsInvulnerable { get; private set; }

    #region Events
    public event Action OnDeath;
    public event Action<float> OnInvincibilityStarted;
    public event Action OnInvincibilityEnded;
    #endregion

    private void Awake()
    {
        //Remote Config: si no hay internet o la key no esta en el dashboard, quedan los valores del Inspector.
        //Va ANTES del corazon extra, asi el +1 de la tienda se suma sobre la vida que vino de Remote Config.
        maxHealth = RemoteConfigManager.GetPlayerMaxHealth((int)maxHealth);
        invincibilityDuration = RemoteConfigManager.GetPlayerInvincibility(invincibilityDuration);
        if (ExtraHeartItem.Consume()) maxHealth += 1;
        CurrentHealth = maxHealth;

        if (knifeObject == null)
        {
            Transform knifeTransform = transform.Find("Knife");
            if (knifeTransform != null)
            {
                knifeObject = knifeTransform.gameObject;
            }
        }
    }

    private void Start()
    {
        EventManager.TriggerEvent(EventType.PlayerHealthChanged, CurrentHealth, maxHealth);
    }

    public void TakeDamage(float amount, string attackerName = "Unknown")
    {
        if (IsInvulnerable || CurrentHealth <= 0f) return;
        CurrentHealth = Mathf.Max(CurrentHealth - amount, 0f);
        EventManager.TriggerEvent(EventType.PlayerHealthChanged, CurrentHealth, maxHealth);
        EventManager.TriggerEvent(EventType.PlayerDamaged);

        if (CurrentHealth <= 0f)
        {
            Die();
        }
        else
        {
            StartCoroutine(InvincibilityRoutine());
        }
    }

    private IEnumerator InvincibilityRoutine()
    {
        IsInvulnerable = true;
        OnInvincibilityStarted?.Invoke(invincibilityDuration);

        yield return new WaitForSeconds(invincibilityDuration);

        IsInvulnerable = false;
        OnInvincibilityEnded?.Invoke();
    }

    private void Die()
    {
        if (knifeObject != null)
        {
            knifeObject.SetActive(false);
        }

        OnDeath?.Invoke();
        EventManager.TriggerEvent(EventType.GameOver);
    }
}