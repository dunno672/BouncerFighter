using UnityEngine;
public abstract class Skill : ScriptableObject
{   
    public bool IsActive = true;
    public float cooldown;
    public int damage;
    public virtual void Initialize(FighterLogic owner) {}
    public virtual void Dispose() {}
    public virtual void StartAiming() {}
    public virtual void Aiming(Vector2 direction) {}
    public virtual void StopAiming() {}
    public virtual void Execute(FighterLogic owner, Vector2 direction) {}
}