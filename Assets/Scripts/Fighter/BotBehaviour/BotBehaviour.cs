using UnityEngine;
public abstract class BotBehaviour : ScriptableObject
{
    public string behaviourName;
    public float windupDuration;
    protected bool isAvailable;
    protected FighterLogic fighterLogic;
    protected Skill runtimeSkill;
    protected IHitzone hitzone;
    protected bool isAiming = false;
    public void SetAvailability(bool available)
    {
        isAvailable = available;
    }
    public void Initialize(FighterLogic owner, Skill skill, IHitzone hitzone)
    {   
        fighterLogic = owner;
        runtimeSkill = skill;
        isAvailable = skill.isAvailable;
        this.hitzone = hitzone;
    }
    public virtual void OnHitCollision(Collision2D collision) {}
    public virtual void OnTick(float dt) {}
}
