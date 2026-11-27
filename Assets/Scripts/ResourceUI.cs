using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ResourceUI : MonoBehaviour {
	private Text displayText;

    void Start() {
		displayText = GetComponent<Text>();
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
