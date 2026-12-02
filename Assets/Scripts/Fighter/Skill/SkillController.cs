using UnityEngine;

public class SkillController : MonoBehaviour
{   
    private FighterLogic fighterLogic;
    [HideInInspector] public Skill runtimePrimary;
    [HideInInspector] public Skill runtimeSecondary;
    public void SetPrimary(Skill skill) => runtimePrimary = Instantiate(skill);
    public void SetSecondary(Skill skill) => runtimeSecondary = Instantiate(skill);
    void Start()
    {   
        fighterLogic = GetComponent<FighterLogic>();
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
