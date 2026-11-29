using UnityEngine;

public class FighterMover : MonoBehaviour
{   
    [SerializeField] private float baseSpeed = 5f;
    [SerializeField] private Vector2 direction;
    private Rigidbody2D rb;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void Start()
    {
        rb.linearVelocity = direction.normalized * baseSpeed;
    }
    void FixedUpdate()
    {
        rb.linearVelocity = rb.linearVelocity.normalized * baseSpeed;
    }
    public void SetBaseSpeed(float speed) => baseSpeed = speed;
    public void Knockback(Vector2 direction, float force)
    {
        rb.AddForce(direction.normalized * force, ForceMode2D.Impulse);
    }
}
