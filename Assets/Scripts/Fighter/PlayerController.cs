using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerController : MonoBehaviour
{   
          
    [SerializeField] private GameEvent<float> OnPrimarySkillCooldown;
    [SerializeField] private GameEvent<float> OnSecondarySkillCooldown;
    private PlayerControls playerControls;
    private FighterLogic fighterLogic;
    private SkillController skillController;
    private Vector2[] inputs = new Vector2[2];
    private Skill currentSkill;
    private bool isAiming = false;
    void Awake()
    {   
        playerControls = new PlayerControls();
        fighterLogic = GetComponent<FighterLogic>();
        skillController = GetComponent<SkillController>();
    }
    void Start()
    {
        SetupGamepadInputs(skillController.runtimePrimary, playerControls.Player.UsePrimary, 0);
        SetupGamepadInputs(skillController.runtimeSecondary, playerControls.Player.UseSecondary, 1);
        SetupKeyboardnMouseInputs(playerControls.Player);
    }
    private void SetupGamepadInputs(Skill skill, InputAction action, int inputsIndex)
    {
        if (skill == null) return;
        action.started += _ => {
            if (isAiming) return;
            skill.StartAiming();
            isAiming = true;
        };
        action.canceled += _ =>
        {   
            if (!isAiming) return;
            isAiming = false;
            skill.StopAiming();
            if (inputs[inputsIndex].magnitude < 0.2f) return;
            skill.Execute();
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
            ChangingAimPoint(inputs[inputsIndex]);
            skill.Aiming();
        };
    }
    private void SetupKeyboardnMouseInputs(PlayerControls.PlayerActions playerActions)
    {   
        playerActions.AimPrimary.started += _ => {
            if (!skillController.runtimePrimary.isAvailable) return;
            SwitchSkill(skillController.runtimePrimary);
            isAiming = !isAiming;
            if (isAiming) currentSkill.StartAiming();
            else currentSkill.StopAiming();
        };
        playerActions.AimSecondary.started += _ => {
            if (!skillController.runtimeSecondary.isAvailable) return;
            SwitchSkill(skillController.runtimeSecondary);
            isAiming = !isAiming;
            if (isAiming) currentSkill.StartAiming();
            else currentSkill.StopAiming();
        };
        playerActions.Execute.performed += _ => {
            if (currentSkill == null || !isAiming) return;
            isAiming = false;
            currentSkill.StopAiming();
            currentSkill.Execute();
            if (currentSkill == skillController.runtimePrimary)
            {
                OnPrimarySkillCooldown.Raise(currentSkill.cooldown);
            }
            else
            {
                OnSecondarySkillCooldown.Raise(currentSkill.cooldown);
            }
        };
    }
    private void SwitchSkill(Skill skill)
    {
        if (currentSkill != skill) {
            currentSkill?.StopAiming();
            currentSkill = skill;
            isAiming = false;
        }
    }
    private void Update()
    {
        if (isAiming && currentSkill != null)
        {
            Vector2 screenPos = Mouse.current.position.ReadValue();
            Vector2 worldPos = Camera.main.ScreenToWorldPoint(screenPos);
            Vector2 direction = (worldPos - (Vector2)fighterLogic.transform.position).normalized;
            fighterLogic.aimPoint.right = direction;
            currentSkill.Aiming();
        }
    }
    void ChangingAimPoint(Vector2 input)
    {
        if (input == Vector2.zero) return;
        fighterLogic.aimPoint.right = input.normalized;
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
