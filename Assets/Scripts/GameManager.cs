using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static event Action OnGameOver;
    public static event Action<bool> OnGamePause;
    public static bool isGameOver { get; private set; }
    public static bool isGamePaused { get; private set; }
    public static bool isBoomerClicked { get; private set; }

    public static bool isLevelUpFruit { get; private set; }

    public static List<Fruit> fruits = new List<Fruit>();

    private void Awake()
    {
        isGamePaused = false;
        isGameOver = false;
        isLevelUpFruit = false;
        isBoomerClicked = false;
    }
    public static void GameOver()
    {
        if(isGameOver) return;
        isGameOver = true;
        OnGameOver?.Invoke();
    }
    public static void GamePause(bool isPause)
    {
        isGamePaused = isPause;
        OnGamePause?.Invoke(isPause);
    }
    public static void BoomerClick()
    {
        isBoomerClicked = true;
    }
    public static void DisableBoomerClick()
    {
        isBoomerClicked = false;
    }
    public static void LevelUpClick() 
    {
        isLevelUpFruit = true;
    }
    public static void DisableLevelUp()
    {
        isLevelUpFruit = false;
    }
}
