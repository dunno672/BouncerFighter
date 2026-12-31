using UnityEngine;

[CreateAssetMenu(fileName = "newJabInfo", menuName = "Fighter/SkillInfo/Jab")]
public class JabInfo : SkillInfo
{   
    public override SkillRuntime CreateSkillRuntime()
    {
        return new JabRuntime();
    }
}
public class JabRuntime : SkillRuntime
{   
    protected GameObject aimingRuntime;
    protected GameObject executeRuntime;
    protected bool isAiming;
    protected SpriteRenderer executeSpriteRenderer;
    public override void Initialize(SkillInfo info, FighterLogic owner)
    {
        base.Initialize(info, owner);
        isAiming = false;
        if (info.aimingPrefab != null)
        {
            aimingRuntime = Object.Instantiate(info.aimingPrefab, owner.transform);
            aimingRuntime.SetActive(false);
        }
        if (info.executePrefab != null)
        {
            executeRuntime = Object.Instantiate(info.executePrefab, owner.transform);
            executeRuntime.GetComponent<IExecuteObject>().skillInfo = info;
            executeSpriteRenderer = executeRuntime.GetComponentInChildren<SpriteRenderer>(true);
        }
    }
    protected override void OnAiming(Transform target)
    {
        if (!isAiming)
        {
            isAiming = true;
            if (aimingRuntime != null) aimingRuntime.SetActive(true);
        }
        isAiming = true;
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
        if (executeRuntime != null)
        {
            executeRuntime.transform.right = target.position - owner.transform.position;
            executeSpriteRenderer.flipY = !owner.FacingVisualTo(target);
            executeRuntime.GetComponent<IExecuteObject>()?.Execute();
        }
    }
}
