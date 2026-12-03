using UnityEngine;

public class Hitzone : MonoBehaviour, IHitzone
{   
    SpriteRenderer spriteRenderer;
    Color originalColor;
    Color redColor;
    public bool isInzone = false;
    public bool IsInzone => isInzone;
    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;
        redColor = new Color(0.8f, 0f, 0f, spriteRenderer.color.a);
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Fighter"))
        {
            isInzone = true;
            spriteRenderer.color = redColor;
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Fighter"))
        {   
            isInzone = false;
            spriteRenderer.color = originalColor;
        }
    }
    public void SetHitzoneVisual(bool state)
    {
        if (spriteRenderer != null) spriteRenderer.enabled = state;
    }
}
