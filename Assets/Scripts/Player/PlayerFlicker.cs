using System.Collections;
using UnityEngine;

public class PlayerFlicker : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private ParticleSystem dmgParticles;

    [Header("Flicker Settings")]
    [SerializeField] private float flickerInterval = 0.08f;
    [SerializeField] private Color flickerColor = new Color(1f, 0f, 0f, 0.5f);

    private Coroutine _flickerCoroutine;
    private Color _originalColor;

    private void Awake()
    {
        if (playerHealth == null) playerHealth = GetComponent<PlayerHealth>();
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (dmgParticles == null)
        {
            Transform particlesTransform = transform.Find("Dmg_Particles");
            if (particlesTransform != null)
            {
                dmgParticles = particlesTransform.GetComponent<ParticleSystem>();
            }
        }

        if (spriteRenderer != null)
        {
            _originalColor = spriteRenderer.color;
        }
    }

    private void OnEnable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnInvincibilityStarted += StartFlicker;
            playerHealth.OnInvincibilityEnded += StopFlicker;
            playerHealth.OnDeath += StopFlicker;
        }
    }

    private void OnDisable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnInvincibilityStarted -= StartFlicker;
            playerHealth.OnInvincibilityEnded -= StopFlicker;
            playerHealth.OnDeath -= StopFlicker;
        }
    }

    private void StartFlicker(float duration)
    {
        PlayDamageParticles();

        if (_flickerCoroutine != null) StopCoroutine(_flickerCoroutine);
        _flickerCoroutine = StartCoroutine(FlickerRoutine(duration));
    }

    private void StopFlicker()
    {
        if (_flickerCoroutine != null)
        {
            StopCoroutine(_flickerCoroutine);
            _flickerCoroutine = null;
        }
        ResetColor();
    }

    private void PlayDamageParticles()
    {
        if (dmgParticles != null)
        {
            dmgParticles.Play();
        }
    }

    private IEnumerator FlickerRoutine(float duration)
    {
        float elapsed = 0f;
        bool useFlickerColor = false;

        while (elapsed < duration)
        {
            useFlickerColor = !useFlickerColor;

            if (spriteRenderer != null)
            {
                spriteRenderer.color = useFlickerColor ? flickerColor : _originalColor;
            }

            yield return new WaitForSeconds(flickerInterval);
            elapsed += flickerInterval;
        }

        ResetColor();
    }

    private void ResetColor()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = _originalColor;
        }
    }
}