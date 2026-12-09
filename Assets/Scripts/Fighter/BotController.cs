using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

public class BotController : MonoBehaviour
{   
    [FormerlySerializedAs("botNeftMultiply")]
    [SerializeField] int botNerfMultiplier;
    private FighterLogic fighterLogic;
    private SkillController skillController;
    private BotBehaviour primaryBehaviour;
    private BotBehaviour secondaryBehaviour;
    private IHitzone[] hitzones = new IHitzone[2];
    void Awake()
    {   
        fighterLogic = GetComponent<FighterLogic>();
        skillController = GetComponent<SkillController>();
    }
    void Start()
    {   
        skillController.runtimePrimary.cooldown *= botNerfMultiplier;
        skillController.runtimeSecondary.cooldown *= botNerfMultiplier;
        IHitzone[] found = GetComponentsInChildren<IHitzone>(true);
        int i = 0;
        if (skillController.runtimePrimary.hasHitzone && i < found.Length) {
            hitzones[0] = found[i++];
            hitzones[0].SetHitzoneVisual(false);
        }
        if (skillController.runtimeSecondary.hasHitzone && i < found.Length) {
            hitzones[1] = found[i++];
            hitzones[1].SetHitzoneVisual(false);
        }
        primaryBehaviour = Instantiate(fighterLogic.fighterInfo.primaryBehaviour);
        secondaryBehaviour = Instantiate(fighterLogic.fighterInfo.secondaryBehaviour);
        if (primaryBehaviour != null) primaryBehaviour.Initialize(fighterLogic, skillController.runtimePrimary, hitzones[0]);
        if (secondaryBehaviour != null) secondaryBehaviour.Initialize(fighterLogic, skillController.runtimeSecondary, hitzones[1]);
    }
    void Update()
    {   
        if (primaryBehaviour != null) primaryBehaviour.OnTick(Time.deltaTime);
        if (secondaryBehaviour != null) secondaryBehaviour.OnTick(Time.deltaTime);
    }
}
