using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public SoundConfig config;
    public AudioSource sfxSource;
    public AudioSource engineSource;

    private void Start()
    {
        if (engineSource != null && config.boatEngine != null)
        {
            engineSource.clip = config.boatEngine;
            engineSource.loop = true;
            engineSource.Play();
            engineSource.volume = 0; // Start muted
        }
    }

    public void OnBoatMove(bool moving)
    {
        if (engineSource == null) return;
        engineSource.volume = moving ? 0.5f : 0.1f;
    }

    public void PlaySplash() => sfxSource.PlayOneShot(config.splash);
    public void PlayCollect() => sfxSource.PlayOneShot(config.collect);
    public void PlayDeposit() => sfxSource.PlayOneShot(config.deposit);
    public void PlayVictory() => sfxSource.PlayOneShot(config.victory);
    public void PlayDefeat() => sfxSource.PlayOneShot(config.defeat);
}