using UnityEngine;

public class SplashEffect : MonoBehaviour
{
    public ParticleSystem splashParticles;
    public GameEvent onSplashEvent;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Trash") || other.CompareTag("Player"))
        {
            // Simple check to see if it's the water surface
            // In a real project with ZippyWater, we might listen to its own splash calls,
            // but for modularity we can use this trigger if positioned correctly.
            
            if (splashParticles != null)
            {
                splashParticles.transform.position = new Vector3(other.transform.position.x, transform.position.y, 0);
                splashParticles.Play();
            }
            onSplashEvent?.Raise();
        }
    }
}