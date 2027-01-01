using UnityEngine;

[CreateAssetMenu(fileName = "newJabBehaviourInfo", menuName = "Fighter/BehaviourInfo/Jab")]
public class BehaviourInfoJab : BotBehaviourInfo
{
    public override BotBehaviourRuntime CreateBotBehaviourRuntime()
    {
        return new JabBehaviourRuntime();
    }
}
public class JabBehaviourRuntime : BotBehaviourRuntime
{
}