using UnityEngine;

[CreateAssetMenu(fileName = "newBehaviourJab", menuName = "Fighter/BehaviourInfo/Jab")]
public class BehaviourJabInfo : BehaviourInfo
{
    public override BehaviourRuntime CreateBehaviourRuntime()
    {
        return new BehaviourJabRuntime();
    }
}
public class BehaviourJabRuntime : BehaviourRuntime
{
}