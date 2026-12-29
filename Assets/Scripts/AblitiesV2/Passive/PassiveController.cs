using UnityEngine;

public class PassiveController : MonoBehaviour
{
    private FighterLogic owner;
    private PassiveRuntime passiveRuntime;
    void Awake()
    {
        owner = GetComponent<FighterLogic>();
    }
    void Start()
    {
        if (owner.fighterInfo.passiveInfo != null)
        {
            passiveRuntime = owner.fighterInfo.passiveInfo.CreatePassiveRuntime();
            passiveRuntime.Initialize(owner.fighterInfo.passiveInfo, owner);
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
}
