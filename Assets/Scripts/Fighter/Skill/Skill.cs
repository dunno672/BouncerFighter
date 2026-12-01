using UnityEngine;
public abstract class Skill : ScriptableObject
{
    public float cooldown;
    [HideInInspector] public bool isAvailable = true; 
    private float cooldownTimer;
    public int damage;
    public float force;
    public float impulse;
    public virtual void Tick(FighterLogic owner, float dt)
    {
        if (isAvailable) return;
        else {
            cooldownTimer -= dt;
            if (cooldownTimer <= 0)
            {
                isAvailable = true;
                cooldownTimer = cooldown;
            }
        }
    }
    public virtual void Initialize(FighterLogic owner) {}
    public virtual void Dispose() {}
    public virtual void StartAiming() {}
    public virtual void Aiming(Vector2 direction) {}
    public virtual void StopAiming() {}
    public virtual void Execute(FighterLogic owner, Vector2 direction) {}
}