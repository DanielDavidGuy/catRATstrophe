using System;
using TMPro;
using UnityEngine;

public abstract class LevelElement : MonoBehaviour
{
    public Tile occupiedTile;
    [SerializeField] private TMP_Text popupText;
    [SerializeField] protected ParticleSystem placeParticlePrefab;
    [SerializeField] protected Color placeParticleColor;
    private Vector3 textPosition;
    private Quaternion textRotation;

    void Awake()
    {
        if (popupText == null) return;
        textPosition = popupText.gameObject.transform.position;
        textRotation = popupText.gameObject.transform.rotation;
		ParticleHelper.playParticle(placeParticlePrefab, transform.position, placeParticleColor);
    }

    void LateUpdate()
    {
        if (popupText == null) return;
        popupText.gameObject.transform.position = textPosition;
        popupText.gameObject.transform.rotation = textRotation;
    }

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
