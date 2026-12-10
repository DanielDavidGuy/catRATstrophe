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
		if (ParticleManager.instance != null) ParticleManager.instance.PlayParticle(placeParticlePrefab, transform.position, placeParticleColor);
        if (popupText != null) {
            textPosition = popupText.gameObject.transform.position;
            textRotation = popupText.gameObject.transform.rotation;
        }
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

	public Sprite GetSprite()
	{
		return GetComponent<SpriteRenderer>().sprite;
	}
}
