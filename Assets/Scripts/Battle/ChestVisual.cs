using System;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using Unity.VisualScripting;
using UnityEngine;

public class ChestVisual : MonoBehaviour
{
    [SerializeField] private SerializedDictionary<ChestType, GameObject> _skins;

    public void Change(ChestType chestType)
    {
        foreach (var skin in _skins)
        {
            skin.Value.SetActive(skin.Key == chestType);
        }
    }
}