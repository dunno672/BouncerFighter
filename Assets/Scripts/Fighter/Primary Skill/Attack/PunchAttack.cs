using UnityEngine;

public class PunchAttack : MonoBehaviour, IAttack
{   
    private float force;
    public void SetForce(float force) => this.force = force;
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Fighter"))
        {
            FighterMover fighterMover = collision.gameObject.GetComponent<FighterMover>();
            fighterMover?.Knockback(transform.right, force);
        }
    }
}
