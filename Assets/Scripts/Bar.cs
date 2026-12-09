using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Bar : MonoBehaviour
{
    [SerializeField] TMP_Text title;
    [SerializeField] RectTransform bar;
    protected float initialLength;
    [SerializeField] float fillPercentage;

    void Start()
    {
        initialLength = bar.rect.width;
    }

    void LateUpdate()
    {
        bar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, initialLength * fillPercentage);
    }

    public void SetTitle(string newTitle)
    {
        title.text = newTitle;
    }

    public void SetFillPercentage(float fillPercentage)
    {
        this.fillPercentage = fillPercentage;
    }
}
