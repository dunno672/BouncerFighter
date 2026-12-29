using UnityEngine;
public abstract class PassiveInfo : ScriptableObject
{
    public HitData hitData;
    public float cooldown;
    
    [Header("Visual")]
    public AnimationClip passiveAnimation;
    public Sprite passiveSprite;
    public float spriteDuration;
    public abstract PassiveRuntime CreatePassiveRuntime();
}