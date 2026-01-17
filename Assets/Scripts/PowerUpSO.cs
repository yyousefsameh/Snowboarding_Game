using System;
using UnityEngine;

[CreateAssetMenu(fileName = "PowerUp", menuName = "PowerUpSO")]
public class PowerUpSO : ScriptableObject
{
    [SerializeField] string powerUpType;
    [SerializeField] float powerUpSpeedValue;
    [SerializeField] float powerUpDurationValue;


    public string GetPowerUpType
    {
        get => powerUpType;
    }

    public float GetPowerUpSpeedValue
    {
        get => powerUpSpeedValue;
    }

    public float GetPowerUpDurationValue
    {
        get => powerUpDurationValue;
    }


}
