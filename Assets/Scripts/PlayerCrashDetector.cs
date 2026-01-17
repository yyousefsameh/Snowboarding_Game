using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerCrashDetector : MonoBehaviour
{
    [SerializeField] ParticleSystem playerCrashParticles;
    readonly float timeToRestart = 0.3f;

    PlayerController playerController;


    void Start()
    {
        playerController = FindFirstObjectByType<PlayerController>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerCrash(collision);
    }

    private void PlayerCrash(Collider2D collision)
    {
        int playerCollider = collision.gameObject.layer;
        int floorLayerIndex = LayerMask.NameToLayer("Floor");
        // if the player collides with the floor
        if (playerCollider == floorLayerIndex)
        {
            StopPlayerControls();
            PlayPlayerCrashParticlesEffect();
            Invoke(nameof(RestartLevel), timeToRestart);
        }
    }

    private void StopPlayerControls()
    {
        playerController.DisablePlayerControls();
    }

    private void PlayPlayerCrashParticlesEffect()
    {
        playerCrashParticles.Play();
    }

    private void RestartLevel()
    {
        SceneManager.LoadScene(0);
    }
}
