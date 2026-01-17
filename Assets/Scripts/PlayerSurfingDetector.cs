using UnityEngine;

public class PlayerSurfingDetector : MonoBehaviour
{
    [SerializeField] ParticleSystem surfParticles;
    PowerUpManager powerUpManager;

    void Start()
    {
        powerUpManager = FindFirstObjectByType<PowerUpManager>();
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        PlayerSurfOnSnowSurface(collision);
    }


    void OnCollisionExit2D(Collision2D collision)
    {
        PlayerNotSurfingOnSnowSurface(collision);
    }

    private void PlayerSurfOnSnowSurface(Collision2D collision)
    {
        int playerCollider = collision.gameObject.layer;
        int floorLayerIndex = LayerMask.NameToLayer("Floor");

        if (playerCollider == floorLayerIndex)
        {
            if (!powerUpManager.IsPowerUpActive && !surfParticles.isPlaying)
            {
                PlayingSurfParticles();
            }
            else if (powerUpManager.IsPowerUpActive && surfParticles.isPlaying)
            {
                StopSurfParticles();
            }
        }
    }
    private void PlayerNotSurfingOnSnowSurface(Collision2D collision)
    {
        int playerCollider = collision.gameObject.layer;

        int floorLayerIndex = LayerMask.NameToLayer("Floor");
        // check if the player collides with the floor


        if (playerCollider == floorLayerIndex)
        {
            StopSurfParticles();
        }
    }

    private void PlayingSurfParticles() => surfParticles.Play();


    private void StopSurfParticles() => surfParticles.Stop();

}
