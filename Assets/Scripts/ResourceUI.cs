using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResourceUI : MonoBehaviour {
	private TMP_Text displayText;

    void Start() {
		displayText = GetComponent<TMP_Text>();
    }

    void Update() {
        List<String> texts = new List<string>();
        foreach (KeyValuePair<Material, int> material in Inventory.inventory)
        {
            texts.Add(material.Key.ToString() + ": " + material.Value.ToString());
        }
        displayText.text = string.Join("\n", texts);
    }
}
