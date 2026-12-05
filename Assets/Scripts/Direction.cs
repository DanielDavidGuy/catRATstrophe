
using System.Collections.Generic;
using UnityEngine;

public enum Direction
{
    Up,
    Down,
    Left,
    Right
}

public static class DirectionUtils
{
    public static readonly Dictionary<Direction, Vector2> DirectionDictionary =
        new Dictionary<Direction, Vector2>()
        {
            { Direction.Up, Vector2.up },
            { Direction.Down, Vector2.down },
            { Direction.Left, Vector2.left },
            { Direction.Right, Vector2.right }
        };
}