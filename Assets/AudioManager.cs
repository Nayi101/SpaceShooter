using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip shootSound;
    [SerializeField] private AudioClip explosionSound;
    [SerializeField] private AudioClip powerUpSound;
    [SerializeField] private AudioClip gainLifeSound;
    [SerializeField] private AudioClip damageSound;
    [SerializeField] private AudioClip gameOverSound;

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

    public void PlayShoot()
    {
        sfxSource.PlayOneShot(shootSound, 0.5f);
    }

    public void PlayExplosion()
    {
        sfxSource.PlayOneShot(explosionSound, 0.3f);
    }

    public void PlayPowerUp()
    {
        sfxSource.PlayOneShot(powerUpSound, 0.2f);
    }

    public void PlayExtraLife()
    {
        sfxSource.PlayOneShot(gainLifeSound);
    }

    public void PlayDamage()
    {
        sfxSource.PlayOneShot(damageSound, 2f);
    }

    public void PlayGameOver()
    {
        sfxSource.PlayOneShot(gameOverSound, 0.3f);
    }

    public void PlayMusic()
    {
        musicSource.Play();
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }
}
