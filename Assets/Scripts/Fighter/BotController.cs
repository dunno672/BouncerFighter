using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

public class BotController : MonoBehaviour
{   
    [FormerlySerializedAs("botNeftMultiply")]
    [SerializeField] int botNerfMultiplier;
    [SerializeField] float windupDuration;
    private FighterLogic fighterLogic;
    private SkillController skillController;
    private Vector2[] inputs = new Vector2[2];
    private IHitzone[] hitzones = new IHitzone[2];
    private bool isUsingSkill = false;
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
    }
    void Update()
    {   
        if (fighterLogic.target != null) inputs[0] = (Vector2)(fighterLogic.target.position - transform.position).normalized;
        UsingSkill(skillController.runtimePrimary, 0);
    }
    private void UsingSkill(Skill skill, int index)
    {   
        if (skill.isAvailable && !isUsingSkill)
        {
            skill.StartAiming();
            skill.Aiming(inputs[index]);
            if (hitzones[index] != null)
            {   
                if (hitzones[index].IsInzone) {
                    StartCoroutine(HitWindupCoroutine(skill, hitzones[index],inputs[index]));
                }
            } 
        }
    }
    IEnumerator HitWindupCoroutine(Skill skill, IHitzone hitzone, Vector2 lastDirection)
    {   
        hitzone.SetHitzoneVisual(true);
        skill.Aiming(lastDirection);
        isUsingSkill = true;
        yield return new WaitForSecondsRealtime(windupDuration);
        hitzone.SetHitzoneVisual(false);
        skill.StopAiming();
        isUsingSkill = false;
        skill.Execute(fighterLogic, lastDirection);
    }
}
