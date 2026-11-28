using UnityEngine;

public class SyncSpriteMask : MonoBehaviour
{
    private SpriteRenderer sr;
    private SpriteMask mask;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        mask = GetComponent<SpriteMask>();
    }

    void LateUpdate()
    {
        // Cập nhật hình dáng Mask theo đúng frame hiện tại của Animator
        if (mask.sprite != sr.sprite)
        {
            mask.sprite = sr.sprite;
        }
    }
}