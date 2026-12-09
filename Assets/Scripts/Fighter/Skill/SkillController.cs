using UnityEngine;

public class SkillController : MonoBehaviour
{
    private FighterLogic fighterLogic;
    [HideInInspector] public Skill runtimePrimary;
    [HideInInspector] public Skill runtimeSecondary;
    void Awake()
    {   
        fighterLogic = GetComponent<FighterLogic>();
        if (fighterLogic.fighterInfo.primarySkill != null)
        {
            runtimePrimary = Instantiate(fighterLogic.fighterInfo.primarySkill);
            runtimePrimary.Initialize(fighterLogic);
        }
        if (fighterLogic.fighterInfo.secondarySkill != null)
        {
            runtimeSecondary = Instantiate(fighterLogic.fighterInfo.secondarySkill);
            runtimeSecondary.Initialize(fighterLogic);
        }
    }
    void OnDestroy()
    {
        if (runtimePrimary != null) {
            runtimePrimary.Dispose();
            Destroy(runtimePrimary);
        }
        if (runtimeSecondary != null)
        {
            runtimeSecondary.Dispose();
            Destroy(runtimeSecondary);
        }
    }

    void Update()
    {
        if (runtimePrimary != null) runtimePrimary.OnTick(Time.deltaTime);
        if (runtimeSecondary != null) runtimeSecondary.OnTick(Time.deltaTime);
    }
}
