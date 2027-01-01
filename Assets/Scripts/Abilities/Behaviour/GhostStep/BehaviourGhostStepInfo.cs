using UnityEngine;

[CreateAssetMenu(fileName = "newBehaviourGhostStep", menuName = "Fighter/BehaviourInfo/GhostStep")]
public class BehaviourGhostStepInfo : BehaviourInfo
{
    public override BehaviourRuntime CreateBehaviourRuntime()
    {
        return new BehaviourGhostStepRuntime();
    }
}
public class BehaviourGhostStepRuntime : BehaviourRuntime
{
    protected override bool Condition()
    {
        return other != null && skillController.transform.position.y < other.transform.position.y - 1f;
    }
}
