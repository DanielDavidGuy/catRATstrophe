using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField] public static Dictionary<Material, int> inventory;

    void Start()
    {
        inventory = new Dictionary<Material, int>();
        foreach (Material material in Enum.GetValues(typeof(Material)))
            inventory.Add(material, 99);
    }
}
