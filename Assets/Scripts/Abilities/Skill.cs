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
    public float distance;
    public float duration;
    protected FighterLogic owner;
    public virtual void OnTick(float dt)
    {
        if (isAvailable) return;
        cooldownTimer -= dt;
        if (cooldownTimer <= 0)
        {
            isAvailable = true;
        }
    }
    public virtual void Initialize(FighterLogic owner)
    {
        this.owner = owner;
    }
    public virtual void Dispose() {}
    public void StartAiming() {if (!isAvailable) return; OnStartAiming();}
    public void Aiming() 
    {
        if (!isAvailable) return;
        Vector2 direction = owner.aimPoint.right;
        OnAiming(direction);
    }
    public void StopAiming() {if (!isAvailable) return; OnStopAiming();}
    public void Execute()
    {   
        Vector2 direction = owner.aimPoint.right;
        if (!isAvailable) return;
        OnExecute(direction.normalized);
        cooldownTimer = cooldown;
        isAvailable = false;
    }
    protected virtual void OnStartAiming() {}
    protected virtual void OnStopAiming() {}
    protected virtual void OnAiming(Vector2 direction) {}
    protected virtual void OnExecute(Vector2 direction) { }
}