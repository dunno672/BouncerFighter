using DG.Tweening;
using Kadinche.Kassets.Variable;
using UnityEngine;

public class FighterLogic : MonoBehaviour, IDamageable
{   
    [Header("Info")]
    [SerializeField] private FighterInfo fighterInfo;
    [Header("Health")]
    [SerializeField] private IntVariable currentHealth;
    [SerializeField] private FloatVariable healthPercentage; 
    private Passive runtimePassive;
    private Transform target;

    [Header("Visual")]
    [SerializeField] float punchVFXDuration = 0.3f;
    private Transform visualTransform;
    private Vector3 visualOriginalScale;
    private SpriteRenderer fighterSpriteRenderer;

    void Awake()
    {
        gameObject.name += " " + fighterInfo.fighterName;
        currentHealth.Value = fighterInfo.maxHealth;
        healthPercentage.Value = 1f;
        runtimePassive = Instantiate(fighterInfo.passive);
        //Visual
        visualTransform = transform.Find("Visual");
        visualOriginalScale = visualTransform.transform.localScale;
        fighterSpriteRenderer = GetComponentInChildren<SpriteRenderer>();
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
        //Punch VFX
        visualTransform.DOKill();
        visualTransform.localScale = visualOriginalScale;
        visualTransform.DOPunchScale(new Vector3(0.1f, -0.1f, 0f), punchVFXDuration, 1, 0.2f);
    }
    public void TakeDamage(int damage)
    {   
        if (runtimePassive.TakeDamageOveridden) {
            runtimePassive.OnTakeDamage(this, damage);
        } else {
            currentHealth.Value = Mathf.Max(0, currentHealth.Value - damage);
            Debug.Log(gameObject.name + $" taken {damage} damage!");
        }
        UpdateHealthPercentage();
    }
    public void Healing(int amount)
    {
        currentHealth.Value = Mathf.Min(fighterInfo.maxHealth, currentHealth.Value + amount);
        Debug.Log(gameObject.name + $" healed {amount} health!");
        UpdateHealthPercentage();
    }
    void FacingVisualToTarget()
    {   
        if (target == null) return;
        fighterSpriteRenderer.flipY = transform.position.x < target.position.x;
    }
    void UpdateHealthPercentage()
    {
        healthPercentage.Value = (float)currentHealth.Value / fighterInfo.maxHealth;
        Debug.Log($"{gameObject.name} has {healthPercentage.Value*100}% health left");
    }
}
