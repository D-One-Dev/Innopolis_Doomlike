using System.Collections.Generic;
using UnityEngine;
using Zenject;

[RequireComponent(typeof(AudioSource))]
public sealed class GameplayAudio : MonoBehaviour
{
    [SerializeField] private AudioClip backgroundMusic;
    [SerializeField] private AudioClip pistolShot;
    [SerializeField] private AudioClip shotgunShot;
    [SerializeField] private AudioClip playerHurt;
    [SerializeField] private AudioClip enemyHurt;
    [SerializeField] private AudioClip enemyDeath;
    [SerializeField, Range(0f, 1f)] private float musicVolume = 0.28f;
    [SerializeField, Range(0f, 1f)] private float effectsVolume = 0.7f;

    private readonly List<Health> _enemyHealthModels = new List<Health>();
    private AudioSource _audioSource;
    private PlayerHealth _playerHealth;
    private PlayerWeaponController _weaponController;

    [Inject]
    private void Construct(PlayerHealth playerHealth)
    {
        _playerHealth = playerHealth;
    }

    private void Start()
    {
        _audioSource = GetComponent<AudioSource>();
        _audioSource.playOnAwake = false;
        _audioSource.loop = true;
        _audioSource.volume = musicVolume;

        if (backgroundMusic != null)
        {
            _audioSource.clip = backgroundMusic;
            _audioSource.Play();
        }

        _weaponController = FindFirstObjectByType<PlayerWeaponController>();
        if (_weaponController != null)
        {
            _weaponController.Fired += OnWeaponFired;
        }

        if (_playerHealth != null)
        {
            _playerHealth.Damaged += OnPlayerDamaged;
        }

        foreach (HealthBehaviour enemy in FindObjectsByType<HealthBehaviour>(FindObjectsSortMode.None))
        {
            Health health = enemy.HealthModel;
            if (health == null)
            {
                continue;
            }

            health.Damaged += OnEnemyDamaged;
            health.Died += OnEnemyDied;
            _enemyHealthModels.Add(health);
        }
    }

    private void OnDestroy()
    {
        if (_weaponController != null)
        {
            _weaponController.Fired -= OnWeaponFired;
        }

        if (_playerHealth != null)
        {
            _playerHealth.Damaged -= OnPlayerDamaged;
        }

        foreach (Health health in _enemyHealthModels)
        {
            health.Damaged -= OnEnemyDamaged;
            health.Died -= OnEnemyDied;
        }
    }

    private void OnWeaponFired(WeaponConfig weapon)
    {
        bool isShotgun = weapon != null && weapon.DisplayName.ToLower().Contains("shotgun");
        PlayEffect(isShotgun ? shotgunShot : pistolShot);
    }

    private void OnPlayerDamaged(DamageInfo damage)
    {
        PlayEffect(playerHurt);
    }

    private void OnEnemyDamaged(DamageInfo damage)
    {
        PlayEffect(enemyHurt);
    }

    private void OnEnemyDied()
    {
        PlayEffect(enemyDeath);
    }

    private void PlayEffect(AudioClip clip)
    {
        if (clip != null && _audioSource != null)
        {
            _audioSource.PlayOneShot(clip, effectsVolume);
        }
    }
}
