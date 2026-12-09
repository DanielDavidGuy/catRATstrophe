using System;
using System.Collections.Generic;
using UnityEngine;

public enum TowerStat { Damage, Angles, Health, FireRate, ShootForce, Range }

public class TowerSlot : MonoBehaviour
{
    [SerializeField] public Tower tower;
    [SerializeField] protected SpriteRenderer towerSpriteRenderer;
    [SerializeField] protected Color affordColor, cannotAffordColor;
    [SerializeField] protected bool startSelected;
    [NonSerialized] public String towerName;
    [NonSerialized] public Dictionary<TowerStat, float> towerStats;
    [NonSerialized] public Dictionary<Material, int> towerCost;
    public static Dictionary<TowerStat, float> maxStat;
    private SpriteRenderer spriteRenderer;
    
    void Start()
    {
        towerName = tower.towerName;
        towerStats = getStats(tower);
        towerCost = tower.getCost();
        updateMaxStats();
        spriteRenderer = GetComponent<SpriteRenderer>();
        towerSpriteRenderer.sprite = tower.GetSprite();
    }

    public void Select()
    {
        return;
    }

    Dictionary<TowerStat, float> getStats(Tower tower)
    {
        return new Dictionary<TowerStat, float>()
        {
            {TowerStat.Damage, tower.damage},
            {TowerStat.Angles, tower.shootingAngles.Count + 1},
            {TowerStat.Health, tower.health},
            {TowerStat.FireRate, tower.reloadTime},
            {TowerStat.ShootForce, tower.shootForce},
            {TowerStat.Range, tower.GetDetectionRange()},
        };
    }
    
    void updateMaxStats()
    {
        if (maxStat == null) {
            maxStat = new Dictionary<TowerStat, float>(towerStats);
            return;
        }

        foreach (KeyValuePair<TowerStat, float> currentStat in towerStats)
        {
            if (maxStat[currentStat.Key] < currentStat.Value)
            {
                maxStat[currentStat.Key] = currentStat.Value;
            }
        }
    }

    void Update()
    {
        if (tower.canBeAfforded()) spriteRenderer.color = affordColor;
        else spriteRenderer.color = cannotAffordColor;
    }
}
