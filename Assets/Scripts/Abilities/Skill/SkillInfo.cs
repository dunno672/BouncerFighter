using UnityEngine;
public abstract class SkillInfo : ScriptableObject
{
    public HitData hitData;
    public float cooldown;
    
    [Header("Visual")]
    public AnimationClip skillAnimation;
    public Sprite skillSprite;
    public float spriteDuration;
    [Header("Additional")]
    public GameObject aimingPrefab;
    public GameObject executePrefab;
    public abstract SkillRuntime CreateSkillRuntime();
}