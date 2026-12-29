using UnityEngine;

[CreateAssetMenu(fileName = "newPassiveInfo", menuName = "Fighter/PassiveInfo")]
public class PassiveInfo : ScriptableObject
{
    public HitData hitData;
    [Header("Visual")]
    public AnimationClip passiveAnimation;
    public Sprite passiveSprite;
    public float spriteDuration;
}