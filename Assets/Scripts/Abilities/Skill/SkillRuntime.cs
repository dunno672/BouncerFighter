using System.Collections;
using UnityEngine;
public abstract class SkillRuntime
{   
    protected FighterLogic owner;
    protected SkillInfo info;
    //runtime
    public bool isAvailable;
    public float runtimeCooldown;
    //visual
    Sprite originalSprite;
    public virtual void Initialize(SkillInfo info, FighterLogic owner)
    {
        this.info = info;
        this.owner = owner;
        isAvailable = true;
        runtimeCooldown = info.cooldown;
        originalSprite = owner.visualSpriteRenderer.sprite;
    }
    public void Aiming(Transform target)
    {
        if (!isAvailable) return;
        OnAiming(target);
    }
    public void CancelAiming()
    {
        if (!isAvailable) return;
        OnCancelAiming();
    }
    public bool Execute(Transform target)
    {   
        if (!isAvailable ) return false;
        //visual
        if (info.skillAnimation != null)
        {
            //update later
        } else if (info.skillSprite != null)
        {
            owner.StartCoroutine(PlaySkillSpriteSwitch());
        }
        //logic
        OnExecute(target);
        isAvailable = false;
        owner.StartCoroutine(CooldownCoroutine());
        return true;
    }
    IEnumerator PlaySkillSpriteSwitch()
    {   
        owner.visualSpriteRenderer.sprite = info.skillSprite;
        yield return new WaitForSeconds(info.spriteDuration);
        owner.visualSpriteRenderer.sprite = originalSprite;
    }
    IEnumerator CooldownCoroutine()
    {
        yield return new WaitForSeconds(runtimeCooldown);
        isAvailable = true;
    }
    //for child classed
    protected abstract void OnAiming(Transform target);
    protected abstract void OnCancelAiming();
    protected abstract void OnExecute(Transform target);
}