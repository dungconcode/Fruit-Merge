using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Fruit_Data", menuName = "ScriptableObjects/Fruit_Data", order = 1)]
public class Fruit_Data : ScriptableObject
{
    public int fruitID;
    public string fruitName;
    public float fruitSize;
    public Color fuitColor;
    public GameObject fruitPrefabs;
}
