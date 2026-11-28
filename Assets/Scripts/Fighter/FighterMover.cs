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
    public void BaseSpeed(float speed) => baseSpeed = speed;
}
