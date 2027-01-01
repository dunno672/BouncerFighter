using UnityEngine;
public abstract class BotBehaviourInfo : ScriptableObject
{   
    public BotSkillStats botSkillStats;
    public abstract BotBehaviourRuntime CreateBotBehaviourRuntime();
}
