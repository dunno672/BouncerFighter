using UnityEngine;

public class SkillJabExecute : MonoBehaviour, IExecuteObject
{   
    public SkillInfo skillInfo {get ; set;}
    private Animator animator;
    void Awake()
    {
        animator = GetComponent<Animator>();
    }
    public void Execute()
    {
        animator.SetTrigger("Execute");   
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Fighter"))
        {
            FighterLogic target = other.GetComponent<FighterLogic>();
            if (target != null)
            {
                target.TakeDamage(skillInfo.hitData.damage);
                KnockbackData knockback = skillInfo.hitData.knockback;
                knockback.direction = transform.right;
                target.TakeKnockback(knockback);
            }
        }
    }
}
