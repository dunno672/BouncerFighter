using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerController : MonoBehaviour
{   
    [SerializeField] private GameEvent<float>[] OnUISkillCooldown;
    private PlayerControls playerControls;
    private SkillController skillController;
    private Transform aimPivot;
    private Transform aimPoint;
    private int currentSkillIndex;
    //input type
    private enum InputType
    {
        Joystick,
        KeyboardMouse
    }
    InputType currentInputType;
    void Awake()
    {   
        playerControls = new PlayerControls();
        skillController = GetComponent<SkillController>();
        currentSkillIndex = -1;
        //aimpivot
        aimPivot = new GameObject("AimPivot").transform;
        aimPivot.SetParent(transform);
        aimPivot.localPosition = Vector3.zero;
        //aimpoint
        aimPoint = new GameObject("AimPoint").transform;
        aimPoint.SetParent(aimPivot);
        aimPoint.localPosition = Vector3.right * 3.0f;
    }
    void OnEnable()
    {
        playerControls.Enable();
    }
    void OnDisable()
    {
        playerControls.Disable();
    }
    void Start()
    {
        SetupGamepadInputs(playerControls.Player.UsePrimary, 0);
        SetupGamepadInputs(playerControls.Player.UseSecondary, 1);
        SetupKeyboardnMouseInputs(playerControls.Player);
    }
    private void SetupGamepadInputs(InputAction action, int inputsIndex)
    {
        action.performed += context =>
        {   
            currentInputType = InputType.Joystick;
            Vector2 input = context.ReadValue<Vector2>();
            aimPoint.localPosition = Vector3.right * 3.0f;
            aimPivot.right = input.normalized;
            if (input.magnitude > 0.2f)
            {   
                ChangeSkill(inputsIndex);
            } else if (currentSkillIndex != -1)
            {   
                ChangeSkill(-1);
            }
        };
        action.canceled += _ =>
        {
            if (currentSkillIndex == -1 || currentInputType != InputType.Joystick) return;
            ExecuteSkill();
        };
            
    }
    private void SetupKeyboardnMouseInputs(PlayerControls.PlayerActions playerActions)
    {   
        playerActions.AimPrimary.started += _ => {
            currentInputType = InputType.KeyboardMouse;
            ChangeSkill(0);
        };
        playerActions.AimSecondary.started += _ => {
            currentInputType = InputType.KeyboardMouse;
            ChangeSkill(1);
        };
        playerActions.Execute.performed += _ => {
            if (currentSkillIndex == -1 || currentInputType != InputType.KeyboardMouse) return;
            ExecuteSkill();
        };
    }
    private void ExecuteSkill()
    {
        if (!skillController.ExecuteSkill(currentSkillIndex, aimPoint)) return;
        OnUISkillCooldown[currentSkillIndex].Raise(skillController.skillInfo[currentSkillIndex].cooldown);
        ChangeSkill(-1);
    }
    private void ChangeSkill(int index)
    {   
        if (index == -1)
        {
            skillController.CancelAimSkill(currentSkillIndex);
            currentSkillIndex = -1;
        }
        else if (currentSkillIndex == -1)
        {
            currentSkillIndex = index;
            skillController.AimSkill(currentSkillIndex, aimPoint);
        }
        else if (currentSkillIndex == index && currentInputType == InputType.KeyboardMouse)
        {
            skillController.CancelAimSkill(currentSkillIndex);
            currentSkillIndex = -1;
        }
        else
        {
            skillController.CancelAimSkill(currentSkillIndex);
            currentSkillIndex = index;
            skillController.AimSkill(currentSkillIndex, aimPoint);
        }
    }
    private void Update()
    {
        if (currentSkillIndex != -1 && currentInputType == InputType.KeyboardMouse)
        {
            Vector2 screenPos = Mouse.current.position.ReadValue();
            aimPoint.position = (Vector2)Camera.main.ScreenToWorldPoint(screenPos); 
            skillController.AimSkill(currentSkillIndex, aimPoint);
        }
    }
}
