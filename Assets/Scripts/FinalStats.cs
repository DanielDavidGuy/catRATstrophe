using TMPro;
using UnityEngine;

public class FinalStats : MonoBehaviour
{
    protected TMP_Text statsText;
    void Start()
    {
        statsText = GetComponent<TMP_Text>();
        statsText.text = $"Final Time:\n{FormatTime(GameManager.instance.getLastTime())}\nRats Killed:\n{GameManager.instance.getLastScore()}";
    }

    string FormatTime(float timeInSeconds)
    {
        int minutes = Mathf.FloorToInt(timeInSeconds / 60f);
        int seconds = Mathf.FloorToInt(timeInSeconds % 60f);
        
        // Outputs "00:00"
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
