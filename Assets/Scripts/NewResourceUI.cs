using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class NewResourceUI : MonoBehaviour
{
    [SerializeField] Dictionary<Material, TMP_Text> texts;

    void Update() {
        foreach (KeyValuePair<Material, int> material in Inventory.inventory)
        {
            texts[material.Key].text = material.Value.ToString();
        }
    }
}
