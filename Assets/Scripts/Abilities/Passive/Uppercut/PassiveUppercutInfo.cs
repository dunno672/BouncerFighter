using UnityEngine;

[CreateAssetMenu(fileName = "newPassiveUppercut", menuName = "Fighter/PassiveInfo/Uppercut")]
public class PassiveUppercutInfo : PassiveInfo
{
    public override PassiveRuntime CreatePassiveRuntime()
    {
        return new PassiveUppercutRuntime();
    }
}
public class PassiveUppercutRuntime : PassiveRuntime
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
