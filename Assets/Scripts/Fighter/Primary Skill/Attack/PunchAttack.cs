using UnityEngine;

public class PunchAttack : MonoBehaviour
{      
    [SerializeField] Skill skill;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Fighter"))
        {
            //FighterMover fighterMover = collision.gameObject.GetComponent<FighterMover>();
            //fighterMover?.Knockback(transform.right, force);

            FighterLogic fighterLogic = collision.gameObject.GetComponent<FighterLogic>();
            fighterLogic.TakeDamage(skill.damage);
        }
    }
}
