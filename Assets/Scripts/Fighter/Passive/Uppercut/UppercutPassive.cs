using UnityEngine;
[CreateAssetMenu(fileName = "UppercutPassive", menuName = "FighterSO/Passive/Uppercut")]
public class UppercutPassive : Passive
{   
    [SerializeField] private int damage = 10;
    void Awake()
    {
        passiveName = "Uppercut";
    }
    protected void TriggerPassive(FighterLogic fighter)
    {
        fighter?.TakeDamage(damage);
    }

    public override void OnHitCollision(FighterLogic owner, Collision2D collision)
    {   
        if (!isActive) return;
        if (collision.gameObject.CompareTag("Fighter") && collision.transform.position.y > owner.transform.position.y + 0.5f)
        {   
            TriggerPassive(collision.gameObject.GetComponent<FighterLogic>());
        }
    }
    

}
