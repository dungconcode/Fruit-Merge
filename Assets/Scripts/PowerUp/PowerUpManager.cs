using UnityEngine;

public class PowerUpManager : MonoBehaviour
{
    public static PowerUpManager Instance;

    public BoomPowerUp boom;
    public LevelUpPowerUp levelUp;
    public ShakePowerUp shake;

    private void Awake()
    {
        Instance = this;
    }
}