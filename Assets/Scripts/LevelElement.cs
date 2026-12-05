using System;
using TMPro;
using UnityEngine;

public abstract class LevelElement : MonoBehaviour
{
    [SerializeField] private TMP_Text popupText;

    public void onHover()
    {
        if (popupText != null) popupText.enabled = true;
    }

    public void offHover()
    {
        if (popupText != null) popupText.enabled = false;
    }

    public virtual void onInteract()
    {
        return;
    }

    public virtual void onMine()
    {
        return;
    }
}
