// using UnityEngine;
// public abstract class BotBehaviour : ScriptableObject
// {
//     public string behaviourName;
//     public float windupDuration;
//     protected FighterLogic owner;
//     protected Skill runtimeSkill;
//     protected IHitzone hitzone;
//     protected bool isAiming = false;
//     public virtual void Initialize(FighterLogic owner, Skill skill, IHitzone hitzone)
//     {   
//         this.owner = owner;
//         runtimeSkill = skill;
//         this.hitzone = hitzone;
//     }
//     public virtual void Dispose() {}
//     public virtual void OnHitCollision(Collision2D collision) {}
//     public virtual void OnTick(float dt) {}
// }
