using UnityEngine;

public class SkillController : MonoBehaviour
{
    private FighterLogic owner;
    private SkillRuntime[] skillRuntime;
    public SkillInfo[] skillInfo;
    void Awake()
    {
        owner = GetComponent<FighterLogic>();
        skillInfo = owner.fighterInfo.skillInfo;
        skillRuntime = new SkillRuntime[skillInfo.Length];
    }
    void Start()
    {   
        for (int i = 0; i < skillRuntime.Length; i++)
        {
            if (skillInfo[i] != null)
            {
                skillRuntime[i] = skillInfo[i].CreateSkillRuntime();
                skillRuntime[i].Initialize(skillInfo[i], owner);
            }
        }
    }
    public void AimSkill(int index, Transform target)
    {
        if (skillRuntime[index] != null)
        {
            skillRuntime[index].Aiming(target);
        }
    }
    public void CancelAimSkill(int index)
    {
        if (skillRuntime[index] != null)
        {
            skillRuntime[index].CancelAiming();
        }
    }
    public void CancelAllAim()
    {
        for (int i = 0; i < skillRuntime.Length; i++)
        {
            CancelAimSkill(i);
        }
    }
    public bool ExecuteSkill(int index, Transform target)
    {
        if (skillRuntime[index] != null)
        {
            return skillRuntime[index].Execute(target);
        }
        return false;
    }
    public void MultiplySkillCooldown(int index, float factor)
    {
        if (skillRuntime[index] != null)
        {
            skillRuntime[index].runtimeCooldown *= factor;
        }
    }
    public bool IsAvailable(int index)
    {
        return skillRuntime[index] != null && skillRuntime[index].isAvailable;
    }
}
