using UnityEngine;

[DefaultExecutionOrder(100)]
public class BotController : MonoBehaviour
{   
    private BehaviourInfo[] botBehaviourInfo;
    private BehaviourRuntime[] behaviourRuntime;
    private SkillController skillController;
    void Awake()
    {
        skillController = GetComponent<SkillController>();
        botBehaviourInfo = new BehaviourInfo[skillController.skillInfo.Length];
        behaviourRuntime = new BehaviourRuntime[skillController.skillInfo.Length];
        
    }
    void Start()
    {
        for (int i = 0; i < botBehaviourInfo.Length; i++)
        {
            if (skillController.skillInfo[i] != null && skillController.skillInfo[i].botBehaviourInfo != null)
            {
                botBehaviourInfo[i] = skillController.skillInfo[i].botBehaviourInfo;
                behaviourRuntime[i] = botBehaviourInfo[i].CreateBehaviourRuntime();
                behaviourRuntime[i].Initialize(botBehaviourInfo[i], this, skillController, i, GetComponent<FighterLogic>());
            }
        }
    }
    private void Update()
    {
        for (int i = 0; i < behaviourRuntime.Length; i++)
        {
            if (behaviourRuntime[i] != null)
            {
                behaviourRuntime[i].Aiming();
            }
        }
    }
    private void FixedUpdate() {
        for (int i = 0; i < behaviourRuntime.Length; i++)
        {
            if (behaviourRuntime[i] != null && behaviourRuntime[i].IsBusy) return;
        }
        for (int i = 0; i < behaviourRuntime.Length; i++)
        {
            if (behaviourRuntime[i] != null && behaviourRuntime[i].TryExecuteSkill())
            {
                return;
            }
        }
    }
}
