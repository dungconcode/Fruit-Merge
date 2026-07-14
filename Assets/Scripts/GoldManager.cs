using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoldManager : MonoBehaviour
{
    public static GoldManager Instance;
    public int gold { get; private set; }

    private void Awake()
    {
        Instance = this;
        gold = PlayerPrefs.GetInt("Gold", 0);
    }
    public void AddGold(int amount)
    {
        gold += amount;
        PlayerPrefs.SetInt("Gold", gold);
    }
    public bool SpendGold(int amount)
    {
        if (gold < amount)
            return false;

        gold -= amount;
        PlayerPrefs.SetInt("Gold", gold);
        return true;
    }

}
