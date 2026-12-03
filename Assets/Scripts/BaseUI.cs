using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BaseUI : MonoBehaviour {
    [SerializeField] FoodBowl bowl;
	private TMP_Text displayText;

    void Start() {
		displayText = GetComponent<TMP_Text>();
    }

    void Update() {
        List<String> texts = new List<string>();
        displayText.text = "Health: " + bowl.health.ToString();
    }
}
