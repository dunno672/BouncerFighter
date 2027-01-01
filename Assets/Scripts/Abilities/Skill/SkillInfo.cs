using UnityEngine;
public abstract class SkillInfo : ScriptableObject
{   
    public HitData hitData;
    public float range;
    public float cooldown;
    
    [Header("Visual")]
    public AnimationClip skillAnimation;
    public Sprite skillSprite;
    public float spriteDuration;
    [Header("Additional")]
    public GameObject aimingPrefab;
    public GameObject executePrefab;
    [Header("BotBehaviour")]
    public BotBehaviourInfo botBehaviourInfo;
    public abstract SkillRuntime CreateSkillRuntime();
}