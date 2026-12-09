using UnityEngine;
using System.Collections;
[CreateAssetMenu(fileName = "HitingBehaviour", menuName = "FighterSO/Behaviour/Hitting")]
public class HittingBehaviour : BotBehaviour
{
    public override void OnTick(float dt)
    {   
        if (fighterLogic.target == null) return;
        if (fighterLogic.target != null && runtimeSkill != null) UsingSkill(runtimeSkill, (Vector2)(fighterLogic.target.position - fighterLogic.transform.position).normalized);
    }   
    private void UsingSkill(Skill skill, Vector2 direction)
    {   
        if (!skill.isAvailable || isAiming) return;
        skill.StartAiming();
        skill.Aiming(direction);
        if (hitzone != null)
        {   
            if (hitzone.IsInzone) {
                fighterLogic.StartCoroutine(HitWindupCoroutine(skill, hitzone, direction));
            }
        } 
    }
    
    IEnumerator HitWindupCoroutine(Skill skill, IHitzone hitzone, Vector2 lastDirection)
    {   
        hitzone.SetHitzoneVisual(true);
        skill.Aiming(lastDirection);
        isAiming = true;
        yield return new WaitForSecondsRealtime(windupDuration);
        hitzone.SetHitzoneVisual(false);
        skill.StopAiming();
        isAiming = false;
        skill.Execute(fighterLogic, lastDirection);
    }
}
