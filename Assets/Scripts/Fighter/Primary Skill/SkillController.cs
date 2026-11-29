using UnityEngine;

public class SkillController : MonoBehaviour
{   
    private FighterLogic fighterLogic;
    private Skill runtimePrimary;
    private Skill runtimeSecondary;
    public void SetFighterLogic(FighterLogic fighterLogic) => this.fighterLogic = fighterLogic;
    public void SetPrimary(Skill skill) => runtimePrimary = Instantiate(skill);
    //public void SetSecondary(Skill skill) => runtimeSecondary = Instantiate(skill);
    void Start()
    {
        runtimePrimary.Initialize(fighterLogic);
        //runtimeSecondary.Initialize(fighterLogic);
    }
    void OnDisable()
    {
        runtimePrimary.Dispose();
        //runtimeSecondary.Dispose();
    }

}
