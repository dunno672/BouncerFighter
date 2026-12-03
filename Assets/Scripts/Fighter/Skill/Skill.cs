using UnityEngine;
public abstract class Skill : ScriptableObject
{   
    [Header("Cooldown")]
    [HideInInspector] public bool isAvailable = true; 
    public float cooldown;
    private float cooldownTimer;
    [Header("Attack Properties")]
    [HideInInspector] public bool hasHitzone = false;
    public int damage;
    public float force;
    public float duration;
    public virtual void Tick(FighterLogic owner, float dt)
    {
        if (isAvailable) return;
        cooldownTimer -= dt;
        if (cooldownTimer <= 0)
        {
            isAvailable = true;
            cooldownTimer = cooldown;
        }
    }
    public virtual void Initialize(FighterLogic owner) {}
    public virtual void Dispose() {}
    public void StartAiming() {if (!isAvailable) return; OnStartAiming();}
    public void Aiming(Vector2 direction) {if (!isAvailable) return; OnAiming(direction);}
    public void StopAiming() {if (!isAvailable) return; OnStopAiming();}
    public void Execute(FighterLogic owner, Vector2 direction)
    {
        if (!isAvailable) return;

        OnExecute(owner, direction);
        isAvailable = false;
        cooldownTimer = cooldown;
    }
    protected virtual void OnStartAiming() {}
    protected virtual void OnStopAiming() {}
    protected virtual void OnAiming(Vector2 direction) {}
    protected virtual void OnExecute(FighterLogic owner, Vector2 direction) { }
}