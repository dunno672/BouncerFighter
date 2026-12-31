using UnityEngine;
using System;
[Serializable]
public struct HitData
{
    public int damage;
    public KnockbackData knockback;
}
[Serializable]
public struct KnockbackData
{
    [HideInInspector] public Vector2 direction;
    public float distance;
    public float duration;
    public KnockbackData(Vector2 direction, float distance, float duration)
    {
        this.direction = direction;
        this.distance = distance;
        this.duration = duration;
    }
}
