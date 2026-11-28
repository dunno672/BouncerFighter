using UnityEngine;
public abstract class Passive : ScriptableObject
{
    public string PassiveName;
    public bool IsActive = true;
    public bool TakeDamageOveridden = false;
    public void SetActivePassive(bool active)
    {
        IsActive = active;
    }
    public virtual void OnHitCollision(FighterLogic owner, Collision2D collision) {}
    public virtual void OnTakeDamage(FighterLogic owner, int damage) {}
    public virtual void OnTick(FighterLogic owner, float dt) {}
}
