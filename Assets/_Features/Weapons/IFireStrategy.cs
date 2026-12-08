using System;
using UnityEngine;

public interface IFireStrategy
{
    void Fire(Vector2 origin, Vector2 facing, Action<Vector2> shoot);
}
