using UnityEngine;
using System.Collections;
[CreateAssetMenu(fileName = "UppercutPassive", menuName = "FighterSO/Passive/Uppercut")]
public class UppercutPassive : Passive
{   
    [SerializeField] private int damage = 10;
    private Sprite baseSprite;
    private SpriteRenderer ownerSpriteRenderer;
    private Coroutine passiveCoroutine;

    void Awake()
    {
        passiveName = "Uppercut";
    }
    public override void Initialize(FighterLogic owner)
    {
        base.Initialize(owner);
        ownerSpriteRenderer = owner.GetComponentInChildren<SpriteRenderer>();
        if (ownerSpriteRenderer != null)
        {
            baseSprite = ownerSpriteRenderer.sprite;
        }
    }
    public override void Dispose()
    {
        if (passiveCoroutine != null && owner != null)
        {
            owner.StopCoroutine(passiveCoroutine);
            passiveCoroutine = null;
        }
        if (ownerSpriteRenderer != null && baseSprite != null)
        {
            ownerSpriteRenderer.sprite = baseSprite;
        }
    }

    public override void OnHitCollision(Collision2D collision)
    {   
        if (owner == null) return;
        if (collision.gameObject.CompareTag("Fighter") && collision.transform.position.y > owner.transform.position.y + 0.5f)
        {   
            ResetPasive();
            collision.gameObject.GetComponent<FighterLogic>().TakeDamage(damage);
            passiveCoroutine = owner.StartCoroutine(PassiveCoroutine());
        }
    }
    IEnumerator PassiveCoroutine()
    {   
        if (ownerSpriteRenderer == null) yield break;
        ownerSpriteRenderer.sprite = passiveSprite;
        yield return new WaitForSeconds(1/15f);
        ResetPasive();
    }
    private void ResetPasive()
    {
        if (ownerSpriteRenderer != null && baseSprite != null) ownerSpriteRenderer.sprite = baseSprite;
        if (passiveCoroutine != null) {
            owner.StopCoroutine(passiveCoroutine);
            passiveCoroutine = null;
        }
    }
}
