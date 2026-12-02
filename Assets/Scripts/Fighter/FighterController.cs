using UnityEngine;
using UnityEngine.InputSystem;
public class FighterController : MonoBehaviour
{   
          
    [SerializeField] private GameEvent<float> OnPrimarySkillCooldown;
    [SerializeField] private GameEvent<float> OnSecondarySkillCooldown;
    private PlayerControls playerControls;
    private FighterLogic fighterLogic;
    private SkillController skillController;
    private Vector2[] inputs = new Vector2[2];
    void Awake()
    {   
        playerControls = new PlayerControls();
        fighterLogic = GetComponent<FighterLogic>();
        skillController = GetComponent<SkillController>();
    }
    void Start()
    {
        SetupInputs(skillController.runtimePrimary, playerControls.Player.UsePrimary, 0);
        SetupInputs(skillController.runtimeSecondary, playerControls.Player.UseSecondary, 1);
    }
    private void SetupInputs(Skill skill, InputAction action, int inputsIndex)
    {
        action.started += _ => {
            skill.StartAiming();
        };
        action.canceled += _ =>
        {   
            skill.StopAiming();
            skill.Execute(fighterLogic, inputs[inputsIndex]);
            if (inputsIndex == 0)
            {
                OnPrimarySkillCooldown.Raise(skill.cooldown);
            }
            else
            {
                OnSecondarySkillCooldown.Raise(skill.cooldown);
            }
        };
        action.performed += context => {
            inputs[inputsIndex] = context.ReadValue<Vector2>();
            skill.Aiming(inputs[inputsIndex]);
        };
    }
    void OnEnable()
    {
        playerControls.Enable();
    }
    void OnDisable()
    {
        playerControls.Disable();
    }
}
