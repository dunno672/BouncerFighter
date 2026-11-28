using Kadinche.Kassets.Variable;
using UnityEngine;

public class FighterLogic : MonoBehaviour, IDamageable
{
    [SerializeField] private FighterInfo fighterInfo;
    [SerializeField] private IntVariable currentHealth;
    [SerializeField] private FloatVariable healthPercentage; 
    [SerializeField] private Transform target;

    //Fighter Visual
    private SpriteRenderer fighterSpriteRenderer;
    void Awake()
    {
        gameObject.name += " " + fighterInfo.fighterName;
        currentHealth.Value = fighterInfo.maxHealth;
        //Visual
        fighterSpriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }
    void Update()
    {
        fighterInfo.passive.OnTick(this, Time.deltaTime);
        //Visual
        FacingVisualToTarget();
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        fighterInfo.passive.OnHitCollision(this, collision);
    }
    public void TakeDamage(int damage)
    {   
        if (fighterInfo.passive.TakeDamageOverided) {
            fighterInfo.passive.OnTakeDamage(this, damage);
        } else {
            currentHealth.Value = Mathf.Max(0, currentHealth.Value - damage);
            Debug.Log(gameObject.name + $" taken {damage} damage!");
        }
    }
    public void Healing(int amount)
    {
        currentHealth.Value = Mathf.Min(fighterInfo.maxHealth, currentHealth.Value + amount);
        Debug.Log(gameObject.name + $" healed {amount} health!");
    }
    void FacingVisualToTarget()
    {
        fighterSpriteRenderer.flipY = transform.position.x < target.position.x;
    }
}
