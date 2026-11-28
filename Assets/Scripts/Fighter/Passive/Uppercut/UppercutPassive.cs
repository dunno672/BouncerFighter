using UnityEngine;
[CreateAssetMenu(fileName = "UppercutPassive", menuName = "FighterSO/Passive/Uppercut")]
public class UppercutPassive : Passive
{   
    [SerializeField] private int damage = 10;
    void Awake()
    {
        PassiveName = "Uppercut";
    }
    protected void TriggerPassive(IDamageable IEnemy)
    {
        IEnemy.TakeDamage(damage);
    }

    public override void OnHitCollision(FighterLogic owner, Collision2D collision)
    {   
        if (!IsActive) return;
        if (collision.gameObject.CompareTag("Fighter") && collision.transform.position.y > owner.transform.position.y)
        {   
            TriggerPassive(collision.gameObject.GetComponent<IDamageable>());
        }
    }
    

}
