using UnityEngine;
using UnityEngine.InputSystem;
public class FighterController : MonoBehaviour
{   
    private PlayerControls playerControls;
    private FighterLogic fighterLogic;
    private SkillController skillController;
    private Vector2 primaryInput;
    void Awake()
    {   
        playerControls = new PlayerControls();
        fighterLogic = GetComponent<FighterLogic>();
        skillController = GetComponent<SkillController>();
    }
    void Start()
    {
        playerControls.Player.UsePrimary.started += _ => skillController.runtimePrimary.StartAiming();
        playerControls.Player.UsePrimary.canceled += _ =>
        {
            skillController.runtimePrimary.StopAiming();
            skillController.runtimePrimary.Execute(fighterLogic, primaryInput);  
        };
        playerControls.Player.UsePrimary.performed += context => {
            primaryInput = context.ReadValue<Vector2>();
            skillController.runtimePrimary.Aiming(primaryInput);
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
