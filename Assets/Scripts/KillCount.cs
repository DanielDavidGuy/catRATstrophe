using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class KillCount : MonoBehaviour
{
    [SerializeField] TMP_Text killCountText;

    void Update() {
        killCountText.text = LevelManager.instance.ratsKilled.ToString() + " Slain";
    }
}
