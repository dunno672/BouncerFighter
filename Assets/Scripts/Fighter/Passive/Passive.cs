using UnityEngine;
using UnityEngine.Serialization;
public abstract class Passive : ScriptableObject
{
    public string passiveName;
    public Sprite passiveSprite;
    [HideInInspector] public bool takeDamageOverridden = false;
    protected FighterLogic owner;
    public virtual void Initialize(FighterLogic owner)
    {
        this.owner = owner;
    }
    public virtual void Dispose() {}
    public virtual void OnHitCollision(Collision2D collision) {}
    public virtual void OnTick(float dt) {}
}
