using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    [SerializeField] ScoreManager scoreManager;
    [SerializeField] float torqueAmount = 50f;
    [SerializeField] float basePlayerOnLandSpeed = 7f;
    [SerializeField] float PlayerBoostOnLandSpeed = 10f;
    [SerializeField] ParticleSystem powerUpParticles;
    InputAction moveAction;
    Vector2 moveInput;
    Rigidbody2D playerRigidbody2D;
    SurfaceEffector2D surfaceEffector2D;
    float previousPlayerRotationPosition = 0f;
    float totalPlayerRotation = 0f;

    int playerPowerUpsCount = 0;
    bool canControlMyPlayer = true;



    void Start()
    {
        // Getting input
        moveAction = InputSystem.actions.FindAction("Move");
        playerRigidbody2D = GetComponent<Rigidbody2D>();
        surfaceEffector2D = FindAnyObjectByType<SurfaceEffector2D>();
    }


    void Update()
    {
        PlayerMovement();
        CalculatePlayerFlips();

    }

    private void PlayerMovement()
    {
        if (canControlMyPlayer)
        {
            PlayerRotationMovement();
            PlayerBoost();
        }
    }

    private void PlayerRotationMovement()
    {
        // Getting input
        moveInput = moveAction.ReadValue<Vector2>();
        if (moveInput.x < 0)
        {
            PlayerFlippingLeft();
        }
        else if (moveInput.x > 0)
        {
            PlayerFlippingRight();
        }
    }

    private void PlayerFlippingRight()
    {
        playerRigidbody2D.AddTorque(-torqueAmount);
    }

    private void PlayerFlippingLeft()
    {
        playerRigidbody2D.AddTorque(torqueAmount);
    }

    private void PlayerBoost()
    {
        if (moveInput.y > 0)
        {
            surfaceEffector2D.speed = PlayerBoostOnLandSpeed;
        }
        else
        {
            surfaceEffector2D.speed = basePlayerOnLandSpeed;
        }
    }

    public void DisablePlayerControls()
    {
        canControlMyPlayer = false;
    }



    void CalculatePlayerFlips()
    {
        // get current player rotation in degrees
        float currentPlayerRotationPosition = transform.rotation.eulerAngles.z;

        // calculate total player rotation
        // DeltaAngle returns the shortest angle between two angles
        totalPlayerRotation += Mathf.DeltaAngle(previousPlayerRotationPosition, currentPlayerRotationPosition);
        // check if player flipped
        if (totalPlayerRotation > 340 || totalPlayerRotation < -340)
        {

            totalPlayerRotation = 0;
            scoreManager.AddPoints(100);

        }

        previousPlayerRotationPosition = currentPlayerRotationPosition;
    }




    public void ActivatePlayerPowerUp(PowerUpSO powerUp)
    {
        powerUpParticles.Play();
        playerPowerUpsCount++;
        if (powerUp.GetPowerUpType == "playerShortSpeedDurationTime")
        {
            basePlayerOnLandSpeed += powerUp.GetPowerUpSpeedValue;
            PlayerBoostOnLandSpeed += powerUp.GetPowerUpSpeedValue;
        }
        else if (powerUp.GetPowerUpType == "playerLongSpeedDurationTime")
        {
            basePlayerOnLandSpeed += powerUp.GetPowerUpSpeedValue;
            PlayerBoostOnLandSpeed += powerUp.GetPowerUpSpeedValue;
        }
        else if (powerUp.GetPowerUpType == "PlayerFlippingShortSpeedDurationTime")
        {
            torqueAmount += powerUp.GetPowerUpSpeedValue;
        }
    }

    public void DeactivatePlayerPowerUp(PowerUpSO powerUp)
    {
        playerPowerUpsCount--;
        if (playerPowerUpsCount == 0)
        {
            powerUpParticles.Stop();
        }
        if (powerUp.GetPowerUpType == "playerShortSpeedDurationTime")
        {
            basePlayerOnLandSpeed -= powerUp.GetPowerUpSpeedValue;
            PlayerBoostOnLandSpeed -= powerUp.GetPowerUpSpeedValue;
        }
        else if (powerUp.GetPowerUpType == "playerLongSpeedDurationTime")
        {
            basePlayerOnLandSpeed -= powerUp.GetPowerUpSpeedValue;
            PlayerBoostOnLandSpeed -= powerUp.GetPowerUpSpeedValue;
        }
        else if (powerUp.GetPowerUpType == "PlayerFlippingShortSpeedDurationTime")
        {
            torqueAmount -= powerUp.GetPowerUpSpeedValue;
        }
    }


}
