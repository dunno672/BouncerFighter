using UnityEngine;

[CreateAssetMenu(fileName = "newUppercutInfo", menuName = "Fighter/PassiveInfo/Uppercut")]
public class UppercutInfo : PassiveInfo
{
    public override PassiveRuntime CreatePassiveRuntime()
    {
        return new UppercutRuntime();
    }
}
public class UppercutRuntime : PassiveRuntime
{
    protected override bool Condition(FighterLogic other)
    {
        return conditionData.fighterCollided && other.transform.position.y - 1f > owner.transform.position.y;
    }

    protected override void OnExecute(FighterLogic other)
    {
        other.TakeDamage(info.hitData.damage);
    }
}
