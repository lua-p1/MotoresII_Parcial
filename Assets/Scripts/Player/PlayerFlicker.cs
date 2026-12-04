using System.Collections;
using UnityEngine;

public class PlayerFlicker : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Flicker Settings")]
    [Tooltip("Intervalo en segundos entre cada parpadeo")]
    [SerializeField] private float flickerInterval = 0.08f;

    [Tooltip("Color y transparencia (canal A) durante el parpadeo")]
    [SerializeField] private Color flickerColor = new Color(1f, 0f, 0f, 0.5f);

    private Coroutine _flickerCoroutine;
    private Color _originalColor;

    private void Awake()
    {
        if (playerHealth == null) playerHealth = GetComponent<PlayerHealth>();
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();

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