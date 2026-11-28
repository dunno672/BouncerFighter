using UnityEngine;
using DG.Tweening;

public class FlashVFX : MonoBehaviour
{
    [SerializeField] float startAlpha = 0.9f;
    SpriteRenderer flashSpriteRenderer;
    void Awake()
    {
        flashSpriteRenderer = GetComponent<SpriteRenderer>();
    }
    void OnDisable()
    {
        flashSpriteRenderer.DOKill();
    }
    public void Play(float flashDuration)
    {   
        flashSpriteRenderer.DOKill();
        flashSpriteRenderer.DOFade(startAlpha, 0f);
        flashSpriteRenderer.DOFade(0f, flashDuration).SetEase(Ease.OutQuad);
    }

}
