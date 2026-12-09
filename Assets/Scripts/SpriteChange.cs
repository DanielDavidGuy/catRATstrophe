using UnityEngine;

public class SpriteChange : MonoBehaviour
{
    [SerializeField] protected Sprite[] sprites;

    private SpriteRenderer spriteRenderer;

    public void SetSprite(int index)
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        if (index < 0 || index >= sprites.Length) return;
        spriteRenderer.sprite = sprites[index];
    }
}
