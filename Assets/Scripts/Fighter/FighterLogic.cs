using UnityEngine;

public class FighterLogic : MonoBehaviour
{   
    [Header("Events")] 
    [SerializeField] private GameEvent<SoundData> OnSfxChannel;
    [Header("Info")]
    public FighterInfo fighterInfo;
    [Header("Health")]
    [SerializeField] private int currentHealth;
    private PassiveController passiveController;
    private SkillController skillController;
    //[Header("Visual")]
    private SpriteRenderer visualSpriteRenderer;
    private Animator visualAnimator;
    //VFX
    private FighterVFX fighterVFX;
    [Header("SFX")]
    [SerializeField] private SoundData hitSfx;
    //UI
    private FighterUI fighterUI;
    //Other
    private FighterMover fighterMover;
    private Vector3 originalPosition;
    [HideInInspector] public Transform target;
    [HideInInspector] public Transform aimPoint;
    void Awake()
    {   
        //Info
        gameObject.name += " " + fighterInfo.fighterName;
        fighterMover = GetComponent<FighterMover>();
        fighterMover.SetBaseSpeed(fighterInfo.baseSpeed);
        passiveController = GetComponent<PassiveController>();
        skillController = GetComponent<SkillController>();
        //Visual
        visualSpriteRenderer = GetComponentInChildren<SpriteRenderer>();
        visualSpriteRenderer.sprite = fighterInfo.fighterSprite;
        visualAnimator = GetComponentInChildren<Animator>();
        //VFX
        fighterVFX = GetComponentInChildren<FighterVFX>();
        //UI
        fighterUI = GetComponentInChildren<FighterUI>();
        //Other
        aimPoint = new GameObject("AimPoint").transform;
        aimPoint.SetParent(transform);
        aimPoint.localPosition = Vector3.zero;
    }
    void OnEnable()
    {   
        currentHealth = fighterInfo.maxHealth;
        OnHealthChanged();
        originalPosition = transform.position;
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
        //Visual
        FacingVisualToTarget();
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        //VFX
        fighterVFX.PlayBounceVFX();
    }
    public void TakeDamage(int damage)
    {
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
    public void Knockback(Vector2 direction, float distance, float duration)
    {
        fighterMover.Knockback(direction, distance, duration);
    }
    void FacingVisualToTarget()
    {   
        if (target == null) return;
        visualSpriteRenderer.flipX = transform.position.x < target.position.x;
    }
    void OnHealthChanged()
    {
        float healthPercentage = (float)currentHealth / fighterInfo.maxHealth;
        Debug.Log($"{gameObject.name} has {healthPercentage*100}% health left");
        fighterUI.UpdateHealthUI(healthPercentage, currentHealth);
    }
    public void Reset()
    {   
        transform.position = originalPosition;
        currentHealth = fighterInfo.maxHealth;
    }
    private void FighterDied()
    {
        Debug.Log(gameObject.name + " died!");
        fighterMover.StopFighterMovement();
        visualAnimator.SetTrigger("Die");
        transform.Find("Visual/VFX/VanishingAnim")?.GetComponent<Animator>().SetTrigger("Die");
        GetComponent<Collider2D>().enabled = false;
        fighterUI.HideFighterUI();
        visualSpriteRenderer.flipY = visualSpriteRenderer.flipX;
        target = null;
        //Destroy controllers
        TryGetComponent<PassiveController>(out PassiveController passiveController);
        if (passiveController != null) Destroy(passiveController);
        TryGetComponent<SkillController>(out SkillController skillController);
        if (skillController != null) Destroy(skillController);
        TryGetComponent<BotController>(out BotController botController);
        if (botController != null) Destroy(botController);
        TryGetComponent<PlayerController>(out PlayerController playerController);
        if (playerController != null) Destroy(playerController);
    }
}
