using UnityEngine;
using DG.Tweening;
public class FighterMover : MonoBehaviour
{   
    [SerializeField] private float speed;
    [SerializeField] private Vector2 initialDirection;
    private float baseSpeed = 5f; public void SetBaseSpeed(float speed) => baseSpeed = speed;
    private Vector2 direction;
    bool isKnockbacked = false;
    private Tween knockbackTween;
    private Rigidbody2D rb;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void Start()
    {   
        speed = baseSpeed;
        direction = initialDirection;
        rb.linearVelocity = direction.normalized * speed;
    }
    void FixedUpdate()
    {   
        if (rb.bodyType == RigidbodyType2D.Static) return;
        if (!isKnockbacked) {
            direction = rb.linearVelocity.normalized;
        }
        rb.linearVelocity = direction.normalized * speed;
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        direction = rb.linearVelocity.normalized;
    }
    public void Knockback(KnockbackData knockback)
    {
        if (knockback.direction == Vector2.zero || knockback.distance <= 0 || knockback.duration <= 0) return;
        knockbackTween?.Kill(true);
        isKnockbacked = true;
        speed = knockback.distance * 3f / knockback.duration;
        direction = knockback.direction;
        knockbackTween = DOTween.To(() => speed, x => speed = x, baseSpeed, knockback.duration).SetEase(Ease.OutQuad).OnComplete(() => {
            speed = baseSpeed;
            isKnockbacked = false;
        });
    }
    public void StopFighterMovement()
    {
        rb.linearVelocity = Vector2.zero;
        speed = 0f;
        rb.bodyType = RigidbodyType2D.Static;
    }
}