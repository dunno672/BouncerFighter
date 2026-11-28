using UnityEngine;

public class FighterLogic : MonoBehaviour
{
    [Header("Info")]
    [SerializeField] private FighterInfo fighterInfo;
    [Header("Health")]
    [SerializeField] private int currentHealth;
    private Passive runtimePassive;
    private Transform target;
    [Header("Visual")]
    private SpriteRenderer visualSpriteRenderer;
    //VFX
    private FighterVFX fighterVFX;
    //UI
    private HealthBarUI healthBarUI;
    void Awake()
    {   
        //Info
        gameObject.name += " " + fighterInfo.fighterName;
        currentHealth = fighterInfo.maxHealth;
        GetComponent<FighterMover>().BaseSpeed(fighterInfo.baseSpeed);
        runtimePassive = Instantiate(fighterInfo.passive);
        //Visual
        visualSpriteRenderer = GetComponentInChildren<SpriteRenderer>();
        //VFX
        fighterVFX = GetComponentInChildren<FighterVFX>();
        //UI
        healthBarUI = GetComponentInChildren<HealthBarUI>();
    }
    void Start()
    {   
        //find opponent
        GameObject[] fighters = GameObject.FindGameObjectsWithTag("Fighter");
        foreach (GameObject obj in fighters)
        {
            if (obj != gameObject)
            {
                target = obj.transform;
                break;
            }
        }
        if (target != null)
        {
            Debug.Log(gameObject.name + " found " + target.name);
        }
    }
    void Update()
    {
        runtimePassive.OnTick(this, Time.deltaTime);
        //Visual
        FacingVisualToTarget();
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        runtimePassive.OnHitCollision(this, collision);
        //VFX
        fighterVFX.PlayPunchVFX();
    }
    public void TakeDamage(int damage)
    {   
        if (runtimePassive.TakeDamageOveridden) {
            runtimePassive.OnTakeDamage(this, damage);
        } else {
            currentHealth = Mathf.Max(0, currentHealth - damage);
            Debug.Log(gameObject.name + $" taken {damage} damage!");
        }
        OnHealthChanged();
        //VFX
        fighterVFX.PlayFlashVFX();
        fighterVFX.PlayHitStopVFX();
    }
    public void Healing(int amount)
    {
        currentHealth = Mathf.Min(fighterInfo.maxHealth, currentHealth + amount);
        Debug.Log(gameObject.name + $" healed {amount} health!");
        OnHealthChanged();
    }
    void FacingVisualToTarget()
    {   
        if (target == null) return;
        visualSpriteRenderer.flipY = transform.position.x < target.position.x;
    }
    void OnHealthChanged()
    {
        float healthPercentage = (float)currentHealth / fighterInfo.maxHealth;
        Debug.Log($"{gameObject.name} has {healthPercentage*100}% health left");
        healthBarUI.UpdateHealthUI(healthPercentage);
    }
}
