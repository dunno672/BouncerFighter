using UnityEngine;
using System.Collections;
public abstract class BotBehaviourRuntime
{   
    protected int skillIndex;
    protected FighterLogic other;
    protected BotBehaviourInfo info;
    protected BotController botController;
    protected SkillController skillController;
    protected bool isReacting;
    protected bool isExecuting;
    public bool IsBusy => isReacting || isExecuting;
    public void Initialize(BotBehaviourInfo info, BotController botController, SkillController skillController, int skillIndex, FighterLogic owner)
    {
        this.info = info;
        this.skillController = skillController;
        this.skillIndex = skillIndex;
        this.botController = botController;
        other = owner.target.GetComponent<FighterLogic>();
        skillController.MultiplySkillCooldown(skillIndex, info.botSkillStats.cooldownMultiplier);
    }
    protected bool IsInRange(float range)
    {
        if (other == null) return false;
        float distance = Vector2.Distance(skillController.transform.position, other.transform.position);
        return distance <= range;
    }
    public bool TryExecuteSkill()
    {
        if (!IsBusy && Condition() && skillController.IsAvailable(skillIndex) && IsInRange(skillController.skillInfo[skillIndex].range * 2f))
        {   
            isReacting = true;
            botController.StartCoroutine(ReactCoroutine());
            return true;
        }
        return false;
    }
    public void Aiming()
    {
        if (!isExecuting) return;
        skillController.AimSkill(skillIndex, other.transform);
    }
    private void Execute()
    {   
        if (!isExecuting && Condition() && skillController.IsAvailable(skillIndex) &&  IsInRange(skillController.skillInfo[skillIndex].range * 1.5f))
        {
            isExecuting = true;
            botController.StartCoroutine(ExecuteCoroutine());
        }
    }
    IEnumerator ReactCoroutine()
    {   
        yield return new WaitForSeconds(info.botSkillStats.reactTime);
        isReacting = false;
        Execute();
    }
    IEnumerator ExecuteCoroutine()
    {   
        yield return new WaitForSeconds(info.botSkillStats.windupTime);
        isExecuting = false;
        if (IsInRange(skillController.skillInfo[skillIndex].range)) {
            skillController.ExecuteSkill(skillIndex, other.transform);
        } 
        else
        {
            skillController.CancelAimSkill(skillIndex);
        }
    }
    //for child classed
    protected virtual bool Condition()
    {
        return true;
    }
}
