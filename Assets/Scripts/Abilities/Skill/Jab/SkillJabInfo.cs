using UnityEngine;

[CreateAssetMenu(fileName = "newSkillJab", menuName = "Fighter/SkillInfo/Jab")]
public class SkillJabInfo : SkillInfo
{   
    public override SkillRuntime CreateSkillRuntime()
    {
        return new SkillJabRuntime();
    }
}
public class SkillJabRuntime : SkillRuntime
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
            SpriteRenderer aimingSpriteRenderer = aimingRuntime.GetComponentInChildren<SpriteRenderer>(true);
            aimingSpriteRenderer.size = new Vector2(info.range, 0.6f);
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
        ActiveRuntime(aimingRuntime, target);
    }
    protected override void OnCancelAiming()
    {
        isAiming = false;
        if (aimingRuntime != null) aimingRuntime.SetActive(false);
    }

    protected override void OnExecute(Transform target)
    {
        OnCancelAiming();
        if (executeRuntime != null)
        {
            ActiveRuntime(executeRuntime, target);
            executeSpriteRenderer.flipY = !owner.FacingVisualTo(target);
            executeRuntime.GetComponent<IExecuteObject>()?.Execute();
        }
    }
    private void ActiveRuntime(GameObject runtime, Transform target)
    {
        if (runtime != null)
        {
            Vector2 direction = target.position - owner.transform.position;
            runtime.transform.right = direction.normalized;
            runtime.transform.localPosition = direction.normalized * info.range;
        }
    }
}
