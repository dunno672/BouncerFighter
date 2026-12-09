using UnityEngine;
using System.Collections;
[CreateAssetMenu(fileName = "UppercutPassive", menuName = "FighterSO/Passive/Uppercut")]
public class UppercutPassive : Passive
{   
    [SerializeField] private int damage = 10;
    private Sprite baseSprite;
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
        if (baseSprite == null)
        {
            baseSprite = owner.GetComponentInChildren<SpriteRenderer>().sprite;
        }
        if (!isActive) return;
        if (collision.gameObject.CompareTag("Fighter") && collision.transform.position.y > owner.transform.position.y + 0.5f)
        {   
            TriggerPassive(collision.gameObject.GetComponent<FighterLogic>());
            
            owner.StopCoroutine("PassiveCoroutine");
            owner.StartCoroutine(PassiveCoroutine(owner));
        }
    }
    IEnumerator PassiveCoroutine(FighterLogic owner)
    {   
        SpriteRenderer spriteRenderer = owner.GetComponentInChildren<SpriteRenderer>();
        spriteRenderer.sprite = passiveSprite;
        yield return new WaitForSeconds(1/15f);
        spriteRenderer.sprite = baseSprite;
    }
}
