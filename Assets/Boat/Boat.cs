using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boat : MonoBehaviour
{
    public GameObject lights;
    private int oceanCoins = 0;
    private int storageLevel = 1;
    private int engineLevel = 1;

    public int OceanCoins
    {
        get => oceanCoins;
    }

    public int StorageLevel
    {
        get => storageLevel;
    }

    public int EngineLevel
    {
        get => engineLevel;
    }


    public void ToggleLights()
    {
        bool isActive = lights.activeSelf;
        lights.SetActive(!isActive);
    }

    void Update()
    {
    }

    public void AddCoins(int amount)
    {
        oceanCoins += amount;
    }

    public void TakeCoins(int amount)
    {
        oceanCoins -= amount;
    }

    public void IncreaseStorageLevel()
    {
        storageLevel++;
    }

    public void IncreaseEngineLevel()
    {
        engineLevel++;
    }
}
