using UnityEngine;

public class PunchAttack : MonoBehaviour
{      
    [SerializeField] Skill skill;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Fighter"))
        {
            FighterLogic fighterLogic = collision.gameObject.GetComponent<FighterLogic>();
            fighterLogic.TakeDamage(skill.damage);
            fighterLogic.Knockback(new KnockbackData(transform.right, skill.distance, skill.duration));
        }
    }
}
