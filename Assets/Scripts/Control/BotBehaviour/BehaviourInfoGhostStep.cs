using UnityEngine;

[CreateAssetMenu(fileName = "newGhostStepBehaviourInfo", menuName = "Fighter/BehaviourInfo/GhostStep")]
public class BehaviourInfoGhostStep : BotBehaviourInfo
{
    public override BotBehaviourRuntime CreateBotBehaviourRuntime()
    {
        return new GhostStepBehaviourRuntime();
    }
}
public class GhostStepBehaviourRuntime : BotBehaviourRuntime
{
    protected override bool Condition()
    {
        return skillController.transform.position.y < other.transform.position.y - 1f;
    }
}
