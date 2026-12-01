using UnityEngine;
public abstract class Passive : ScriptableObject
{
    public string passiveName;
    public Sprite passiveSprite;
    public bool isActive = true;
    public bool takeDamageOveridden = false;
    public virtual void OnHitCollision(FighterLogic owner, Collision2D collision) {}
    public virtual void OnTick(FighterLogic owner, float dt) {}
}
