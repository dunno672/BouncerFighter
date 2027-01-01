using UnityEngine;

[CreateAssetMenu(fileName = "newSkillGhostStep", menuName = "Fighter/SkillInfo/GhostStep")]
public class SkillGhostStepInfo : SkillInfo
{   
    public override SkillRuntime CreateSkillRuntime()
    {
        return new SkillGhostStepRuntime();
    }
}
public class SkillGhostStepRuntime : SkillRuntime
{   
    protected GameObject aimingRuntime;
    protected bool isAiming;
    public override void Initialize(SkillInfo info, FighterLogic owner)
    {
        base.Initialize(info, owner);
        isAiming = false;
        if (info.aimingPrefab != null)
        {
            aimingRuntime = Object.Instantiate(info.aimingPrefab, owner.transform);
            aimingRuntime.SetActive(false);
        }
    }
    protected override void OnAiming(Transform target)
    {
        if (aimingRuntime == null) return;
        if (!isAiming)
        {
            isAiming = true;
            aimingRuntime.SetActive(true);
        }
        aimingRuntime.transform.right = target.position - owner.transform.position;
    }
    protected override void OnCancelAiming()
    {
        isAiming = false;
        if (aimingRuntime != null) aimingRuntime.SetActive(false);
    }
    protected override void OnExecute(Transform target)
    {
        isAiming = false;
        if (aimingRuntime != null) aimingRuntime.SetActive(false);
        KnockbackData knockback = info.hitData.knockback;
        knockback.direction = target.position - owner.transform.position;
        owner.TakeKnockback(knockback);
    }
}
