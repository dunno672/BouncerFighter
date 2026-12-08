using UnityEngine;
using UnityEngine.Serialization;
public abstract class Passive : ScriptableObject
{
    public string passiveName;
    public Sprite passiveSprite;
    public bool isActive = true;
    [FormerlySerializedAs("takeDamageOveridden")]
    public bool takeDamageOverridden = false;
    public virtual void OnHitCollision(FighterLogic owner, Collision2D collision) {}
    public virtual void OnTick(FighterLogic owner, float dt) {}
}
