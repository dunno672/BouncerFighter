using System.Collections;
using UnityEngine;

public class FighterLogic : MonoBehaviour
{   
    [Header("Events")] 
    [SerializeField] private GameEvent<SoundData> OnSfxChannel;

    [Header("Info")]
    public FighterInfo fighterInfo;

    [Header("Health")]
    [SerializeField] private int currentHealth;

    //[Header("Visual")]
    [HideInInspector] public SpriteRenderer visualSpriteRenderer;
    private Animator visualAnimator;

    //VFX
    private FighterVFX fighterVFX;
    [Header("SFX")]
    [SerializeField] private SoundData hitSfx;

    //UI
    private FighterUI fighterUI;

    //Other
    public bool IsDead { get; private set; }
    private FighterMover fighterMover;
    [HideInInspector] public Transform target;
    
    void Awake()
    {   
        //Info
        gameObject.name += " " + fighterInfo.fighterName;
        fighterMover = GetComponent<FighterMover>();
        fighterMover.SetBaseSpeed(fighterInfo.baseSpeed);
        //Visual
        visualAnimator = GetComponentInChildren<Animator>();
        //VFX
        fighterVFX = GetComponentInChildren<FighterVFX>();
        //UI
        fighterUI = GetComponentInChildren<FighterUI>();
    }
    void OnEnable()
    {   
        currentHealth = fighterInfo.maxHealth;
        OnHealthChanged();
    }
    void Start()
    {   
        //visual
        visualSpriteRenderer = GetComponentInChildren<SpriteRenderer>();
        visualSpriteRenderer.sprite = fighterInfo.fighterSprite;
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
        //Visual
        FacingVisualTo(target);
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        //VFX
        fighterVFX.PlayBounceVFX();
    }
    //logic
    public void TakeDamage(int damage)
    {
        if (IsDead) return;
        currentHealth = Mathf.Max(0, currentHealth - damage);
        Debug.Log(gameObject.name + $" taken {damage} damage!");
        OnHealthChanged();
        //VFX
        fighterVFX.PlayFlashVFX();
        fighterVFX.PlayHitStopVFX();
        //SFX
        OnSfxChannel.Raise(hitSfx);

        if (currentHealth <= 0)
        {
            FighterDied();
        }
    }
    public void Healing(int amount)
    {
        currentHealth = Mathf.Min(fighterInfo.maxHealth, currentHealth + amount);
        Debug.Log(gameObject.name + $" healed {amount} health!");
        OnHealthChanged();
    }
    public void TakeKnockback(KnockbackData knockback)
    {
        fighterMover.Knockback(knockback);
    }
    public Vector2 GetCurrentDirection()
    {
        return GetComponent<Rigidbody2D>().linearVelocity.normalized;
    }
    //Visual
    public bool FacingVisualTo(Transform target)
    {   
        if (target == null) return false;
        return visualSpriteRenderer.flipX = transform.position.x < target.position.x;
    }
    //UI
    public void OnHealthChanged()
    {
        float healthPercentage = (float)currentHealth / fighterInfo.maxHealth;
        Debug.Log($"{gameObject.name} has {healthPercentage*100}% health left");
        fighterUI.UpdateHealthUI(healthPercentage, currentHealth);
    }
    private void FighterDied()
    {
        if (IsDead) return;
        IsDead = true;
        Debug.Log(gameObject.name + " died!");
        visualAnimator.SetTrigger("Die");
        GetComponent<Collider2D>().enabled = false;
        fighterUI.HideFighterUI();
        target = null;
        GetComponent<SkillController>()?.CancelAllAim();
        if (TryGetComponent(out PlayerController playerController)) playerController.enabled = false;
        if (TryGetComponent(out BotController botController)) botController.enabled = false;
        StartCoroutine(DestroyCoroutine());
    }
    IEnumerator DestroyCoroutine()
    {
        yield return new WaitForSecondsRealtime(1.6f);
        Destroy(gameObject);
    }
}
