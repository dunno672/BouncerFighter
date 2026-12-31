public struct ConditionData
{
    public bool fighterCollided;
    public bool tick;
    public ConditionData(bool state)
    {  
        fighterCollided = state;
        tick = state;
    }
}