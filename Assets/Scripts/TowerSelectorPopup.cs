using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TowerSelectorPopup : MonoBehaviour
{
    [SerializeField] protected CanvasGroup initialPopup;
    [SerializeField] protected TMP_Text towerName;
    [SerializeField] protected TMP_Text description;
    [SerializeField] protected Dictionary<TowerStat, Bar> bars;
    [SerializeField] protected Dictionary<Material, TMP_Text> costs;
    [SerializeField] protected float popupDuration;
    [SerializeField] protected float popupFadeTime;
    protected CanvasGroup canvasGroup;
    protected bool isShowing;
    protected Coroutine coroutine;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void showPopup(TowerSlot towerSlot)
    {
        initialPopup.alpha = 0f;
        towerName.text = towerSlot.towerName;
        description.text = towerSlot.towerDescription;
        foreach (KeyValuePair<TowerStat, Bar> bar in bars)
            setupBar(bar.Key, bar.Value, towerSlot);
        foreach (KeyValuePair<Material, TMP_Text> cost in costs)
            setupCost(cost.Key, cost.Value, towerSlot);

        if (coroutine != null) StopCoroutine(coroutine);
        coroutine = StartCoroutine(showAndFade());
    }

    public IEnumerator showAndFade()
    {
        canvasGroup.alpha = 1;
        yield return new WaitForSeconds(popupDuration);
        float elapsedTime = 0f;

        while (elapsedTime < popupFadeTime)
        {
            canvasGroup.alpha = Mathf.Lerp(1, 0, elapsedTime / popupFadeTime);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        canvasGroup.alpha = 0;
    }

    public void setupBar(TowerStat stat, Bar bar, TowerSlot towerSlot)
    {
        float towerStat = towerSlot.towerStats[stat];
        bar.SetTitle(stat.ToString() + ": " + towerStat);
        bar.SetFillPercentage(towerStat / TowerSlot.maxStat[stat]);
    }

    public void setupCost(Material material, TMP_Text textToSet, TowerSlot towerSlot)
    {
        int towerMaterial = 0;
        if (towerSlot.towerCost.ContainsKey(material)) towerMaterial = towerSlot.towerCost[material];
        textToSet.text = towerMaterial.ToString();
    }
}
