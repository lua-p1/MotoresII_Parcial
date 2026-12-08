using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(GroundDetector))]
[RequireComponent(typeof(PlayerHealth))]
public class PlayerAnimation : MonoBehaviour, IPauseable
{
    private Animator _animator;
    private Rigidbody2D _rb;
    private GroundDetector _groundDetector;
    private PlayerHealth _playerHealth;

    private readonly int _isStillHash = Animator.StringToHash("isStill");
    private readonly int _isWalkingHash = Animator.StringToHash("isWalking");
    private readonly int _isJumpingHash = Animator.StringToHash("isJumping");
    private readonly int _isDeadHash = Animator.StringToHash("isDead");

    private bool _isDead = false;

    void Awake()
    {
        _animator = GetComponent<Animator>();
        _rb = GetComponent<Rigidbody2D>();
        _groundDetector = GetComponent<GroundDetector>();
        _playerHealth = GetComponent<PlayerHealth>();
    }

    void OnEnable()
    {
        if (_playerHealth != null)
            _playerHealth.OnDeath += HandleDeath;
    }

    void OnDisable()
    {
        if (_playerHealth != null)
            _playerHealth.OnDeath -= HandleDeath;
    }

    void Update()
    {
        if (_isDead) return;

        if (!GameManager.IsPlaying)
        {
            _animator.SetBool(_isStillHash, true);
            _animator.SetBool(_isWalkingHash, false);
            _animator.SetBool(_isJumpingHash, false);
            return;
        }

        UpdateAnimations();
    }

    private void UpdateAnimations()
    {
        bool isGrounded = _groundDetector.IsGrounded;
        float horizontalSpeed = Mathf.Abs(_rb.linearVelocity.x);

        bool isJumping = !isGrounded;
        bool isWalking = isGrounded && horizontalSpeed > 0.1f;
        bool isStill = isGrounded && horizontalSpeed <= 0.1f;

        _animator.SetBool(_isJumpingHash, isJumping);
        _animator.SetBool(_isWalkingHash, isWalking);
        _animator.SetBool(_isStillHash, isStill);
    }

    private void HandleDeath()
    {
        _isDead = true;
        _animator.SetBool(_isStillHash, false);
        _animator.SetBool(_isWalkingHash, false);
        _animator.SetBool(_isJumpingHash, false);
        _animator.SetBool(_isDeadHash, true);
    }

    public void Pause()
    {
        if (_animator != null) _animator.speed = 0f;
        enabled = false;
    }

    public void Resume()
    {
        if (_animator != null) _animator.speed = 1f;
        enabled = true;
    }
}