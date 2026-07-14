using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FruitSpawn : MonoBehaviour
{
    public Fruit_Data[] fruit_Datas;
    private Fruit_Data currentFruitData;

    private float wallLeft = -3.25f;
    private float wallRight = 1.4f;
    private void OnEnable()
    {
        FruitPreview.OnFruitSpawn += HandleFruitSpawn;
    }
    private void OnDisable()
    {
        FruitPreview.OnFruitSpawn -= HandleFruitSpawn;
    }
    private void HandleFruitSpawn(int fruitID, Vector3 staSpawn)
    {
        Debug.Log(GameManager.isGamePaused);
        currentFruitData = fruit_Datas[fruitID];
        staSpawn.x = Mathf.Clamp(
        staSpawn.x,
        wallLeft + currentFruitData.fruitSize,
        wallRight - currentFruitData.fruitSize
        );
        Instantiate(currentFruitData.fruitPrefabs, staSpawn, Quaternion.identity);
        
    }
    
}
