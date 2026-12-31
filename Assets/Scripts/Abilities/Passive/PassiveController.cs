using UnityEngine;

public class PassiveController : MonoBehaviour
{
    private FighterLogic owner;
    private PassiveInfo passiveInfo;
    private PassiveRuntime passiveRuntime;
    void Awake()
    {
        owner = GetComponent<FighterLogic>();
    }
    void Start()
    {
        if (owner.fighterInfo.passiveInfo != null)
        {
            passiveInfo = owner.fighterInfo.passiveInfo;
            passiveRuntime = passiveInfo.CreatePassiveRuntime();
            passiveRuntime.Initialize(passiveInfo, owner);
        }
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (passiveRuntime != null)
        {
            FighterLogic other = collision.gameObject.GetComponent<FighterLogic>();
            if (other != null)
            {
                passiveRuntime.conditionData.fighterCollided = true;
                passiveRuntime.TryExecutePassive(other);
                passiveRuntime.conditionData.fighterCollided = false;
            }
        }
    }
    void Update()
    {
        if (passiveRuntime != null && passiveRuntime.conditionData.tick)
        {
            if (passiveInfo.applyToOpponent)
            {
                passiveRuntime.TryExecutePassive(owner.target.GetComponent<FighterLogic>());
            } else
            {
                passiveRuntime.TryExecutePassive(owner);
            }
        }
    }
}
