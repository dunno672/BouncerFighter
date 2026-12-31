using UnityEngine;
public abstract class PassiveInfo : ScriptableObject
{   
    public bool applyToOpponent;
    public HitData hitData;
    public float cooldown;
    
    [Header("Visual")]
    public AnimationClip passiveAnimation;
    public Sprite passiveSprite;
    public float spriteDuration;
    //Runtime
    public abstract PassiveRuntime CreatePassiveRuntime();
}