using UnityEngine;
public abstract class BehaviourInfo : ScriptableObject
{   
    public BehaviourStats botSkillStats;
    public abstract BehaviourRuntime CreateBehaviourRuntime();
}
