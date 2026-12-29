using System.Collections;
using UnityEngine;
public abstract class PassiveRuntime
{   
    protected FighterLogic owner;
    protected PassiveInfo info;
    public ConditionData conditionData;
    public bool isAvailable;
    Sprite originalSprite;
    public void Initialize(PassiveInfo info, FighterLogic owner)
    {
        this.info = info;
        this.owner = owner;
        conditionData = new ConditionData(false);
        isAvailable = true;
        originalSprite = owner.visualSpriteRenderer.sprite;
    }
    public void TryExecutePassive(FighterLogic other)
    {
        if (isAvailable && Condition(other))
        {
            Execute(other);
        }
    }
    private void Execute(FighterLogic other)
    {   
        if (info.passiveAnimation != null)
        {
            //update later
        } else if (info.passiveSprite != null)
        {
            owner.StartCoroutine(PlayPassiveSpriteSwitch());
        }
        OnExecute(other);
        isAvailable = false;
        owner.StartCoroutine(CooldownCoroutine());
    }
    IEnumerator PlayPassiveSpriteSwitch()
    {   
        owner.visualSpriteRenderer.sprite = info.passiveSprite;
        yield return new WaitForSeconds(info.spriteDuration);
        owner.visualSpriteRenderer.sprite = originalSprite;
    }
    IEnumerator CooldownCoroutine()
    {
        yield return new WaitForSeconds(info.cooldown);
        isAvailable = true;
    }
    //for child classed
    protected abstract bool Condition(FighterLogic other);
    protected abstract void OnExecute(FighterLogic other);
}
public struct ConditionData
{
    public bool fighterCollided;
    public ConditionData(bool state)
    {  
        fighterCollided = state;
    }
}