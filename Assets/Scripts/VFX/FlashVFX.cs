using UnityEngine;
using DG.Tweening;

public class FlashVFX : MonoBehaviour
{
    [SerializeField] float startAlpha = 0.9f;
    GameObject flashOverlay;
    SpriteRenderer flashSpriteRenderer;
    void Awake()
    {   
        flashOverlay = transform.Find("FlashOverlay").gameObject;
        flashSpriteRenderer = flashOverlay.GetComponent<SpriteRenderer>();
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
