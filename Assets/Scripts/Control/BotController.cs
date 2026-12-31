using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

public class BotController : MonoBehaviour
{   
    [FormerlySerializedAs("botNeftMultiply")]
    [SerializeField] int botNerfMultiplier;
    private FighterLogic fighterLogic;
    private SkillController skillController;
    // private BotBehaviour runtimePrimaryBehaviour;
    // private BotBehaviour runtimeSecondaryBehaviour;
    // private IHitzone[] hitzones = new IHitzone[2];
    void Awake()
    {   
        fighterLogic = GetComponent<FighterLogic>();
        skillController = GetComponent<SkillController>();
    }
    void Start()
    {   
        // if (skillController.runtimePrimary != null) skillController.runtimePrimary.cooldown *= botNerfMultiplier;
        // if (skillController.runtimeSecondary != null) skillController.runtimeSecondary.cooldown *= botNerfMultiplier;
        // IHitzone[] found = GetComponentsInChildren<IHitzone>(true);
        // int i = 0;
        // if (skillController.runtimePrimary != null && skillController.runtimePrimary.hasHitzone && i < found.Length) {
        //     hitzones[0] = found[i++];
        //     hitzones[0].SetHitzoneVisual(false);
        // }
        // if (skillController.runtimeSecondary != null && skillController.runtimeSecondary.hasHitzone && i < found.Length) {
        //     hitzones[1] = found[i++];
        //     hitzones[1].SetHitzoneVisual(false);
        // }
        // SetupBehaviour(out runtimePrimaryBehaviour, fighterLogic.fighterInfo.primaryBehaviour, skillController.runtimePrimary, 0); 
        // SetupBehaviour(out runtimeSecondaryBehaviour, fighterLogic.fighterInfo.secondaryBehaviour, skillController.runtimeSecondary, 1);
    }
    // void SetupBehaviour(out BotBehaviour runtimeBehaviour, BotBehaviour behaviour, Skill skill, int index = 0)
    // {   
    //     runtimeBehaviour = null;
    //     if (behaviour != null)
    //     {
    //         runtimeBehaviour = Instantiate(behaviour);
    //         runtimeBehaviour.Initialize(fighterLogic, skill, hitzones[index]);
    //     }
    // } 
    // void Update()
    // {   
    //     if (runtimePrimaryBehaviour != null) runtimePrimaryBehaviour.OnTick(Time.deltaTime);
    //     if (runtimeSecondaryBehaviour != null) runtimeSecondaryBehaviour.OnTick(Time.deltaTime);
    // }
    // void OnCollisionEnter2D(Collision2D collision)
    // {
    //     if (runtimePrimaryBehaviour != null) runtimePrimaryBehaviour.OnHitCollision(collision);
    //     if (runtimeSecondaryBehaviour != null) runtimeSecondaryBehaviour.OnHitCollision(collision);
    // }
    // void OnDisable()
    // {
    //     if (runtimePrimaryBehaviour != null) runtimePrimaryBehaviour.Dispose();
    //     if (runtimeSecondaryBehaviour != null) runtimeSecondaryBehaviour.Dispose();
    // }
    // void OnDestroy()
    // {
    //     if (runtimePrimaryBehaviour != null) Destroy(runtimePrimaryBehaviour);
    //     if (runtimeSecondaryBehaviour != null) Destroy(runtimeSecondaryBehaviour);
    // }
}
