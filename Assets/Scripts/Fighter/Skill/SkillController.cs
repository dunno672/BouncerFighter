using UnityEngine;

public class SkillController : MonoBehaviour
{
    private FighterLogic fighterLogic;
    [HideInInspector] public Skill runtimePrimary;
    [HideInInspector] public Skill runtimeSecondary;
    void Start()
    {   
        fighterLogic = GetComponent<FighterLogic>();
        runtimePrimary = Instantiate(fighterLogic.fighterInfo.primarySkill);
        runtimeSecondary = Instantiate(fighterLogic.fighterInfo.secondarySkill);
        runtimePrimary.Initialize(fighterLogic);
        runtimeSecondary.Initialize(fighterLogic);
    }
    void OnDisable()
    {
        runtimePrimary.Dispose();
        runtimeSecondary.Dispose();
    }
    void Update()
    {
        runtimePrimary.Tick(fighterLogic, Time.deltaTime);
        runtimeSecondary.Tick(fighterLogic, Time.deltaTime);
    }
}
