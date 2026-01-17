using UnityEngine;
using UnityEngine.SceneManagement;


public class FinishLine : MonoBehaviour
{

    [SerializeField] ParticleSystem finishLineParticles;
    readonly float timeToRestart = 0.5f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerHitsFinishLine(collision);

    }

    private void PlayerHitsFinishLine(Collider2D collision)
    {
        int finishLineCollider = collision.gameObject.layer;
        int playerLayerIndex = LayerMask.NameToLayer("Player");
        // if the player collides with the finish line

        if (finishLineCollider == playerLayerIndex)
        {
            // play the particle effect
            PlayFinishLineParticlesEffect();
            Invoke(nameof(RestartLevel), timeToRestart);
        }
    }

    private void PlayFinishLineParticlesEffect()
    {
        finishLineParticles.Play();
    }

    private void RestartLevel()
    {
        SceneManager.LoadScene(0);
    }
}
