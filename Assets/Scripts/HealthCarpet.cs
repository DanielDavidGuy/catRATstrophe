using UnityEngine;

public class HealthCarpet : SpriteChange
{

    public void UpdateSprite(int health)
    {
        SetSprite(sprites.Length - health - 1);
    }
}
