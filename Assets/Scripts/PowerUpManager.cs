using TMPro;
using UnityEngine;

public class PowerUpManager : MonoBehaviour
{
    [SerializeField] PowerUpSO powerUp;
    PlayerController playerController;
    float powerUpDurationTimeLeft;
    bool isPowerUpActive = false;
    SpriteRenderer spriteRenderer;

    [SerializeField] TextMeshProUGUI powerUpText;


    void Start()
    {
        playerController = FindFirstObjectByType<PlayerController>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        powerUpDurationTimeLeft = powerUp.GetPowerUpDurationValue;
    }


    void Update()
    {
        PowerUpTimeCounterCountDown();
    }

    private void PowerUpTimeCounterCountDown()
    {
        if (isPowerUpActive)
        {
            if (powerUpDurationTimeLeft > 0)
            {
                powerUpDurationTimeLeft -= Time.deltaTime;
                if (powerUpDurationTimeLeft <= 0)
                {
                    playerController.DeactivatePlayerPowerUp(powerUp);
                    powerUpText.enabled = false;
                    isPowerUpActive = false;
                    Destroy(gameObject);
                }
            }

        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerTakesPowerUp(collision);
    }

    private void PlayerTakesPowerUp(Collider2D collision)
    {
        int powerUpCollider = collision.gameObject.layer;
        int playerLayerIndex = LayerMask.NameToLayer("Player");
        // if the player collides with the power up

        if (powerUpCollider == playerLayerIndex && !isPowerUpActive)
        {
            playerController.ActivatePlayerPowerUp(powerUp);
            spriteRenderer.enabled = false;
            powerUpText.enabled = true;
            isPowerUpActive = true;
        }
    }

    public bool IsPowerUpActive => isPowerUpActive;

}
