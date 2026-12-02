using UnityEngine;
using DG.Tweening;
public class SkillControllerUI : MonoBehaviour
{   
    [SerializeField] private RectTransform cooldownOverlay;
    private GameObject cooldownBlock;
    private Vector3 originalScale;
    void Awake()
    {
        cooldownBlock = transform.Find("CooldownBlock").gameObject;
        originalScale = transform.localScale;
    }
    public void StartCooldown(float duration)
    {   
        cooldownBlock.SetActive(true);
        cooldownOverlay.localScale = new Vector3(1, 1, 1);
        cooldownOverlay.gameObject.SetActive(true);
        cooldownOverlay.DOScaleY(0, duration).SetEase(Ease.Linear).OnComplete(() =>
        {
            cooldownBlock.SetActive(false);
            PlayPopVFX();
        });
    }
    void PlayPopVFX()
    {
        transform.DOKill();
        transform.localScale = originalScale;
        transform.DOPunchScale(new Vector3(0.25f, 0.25f, 0f), 0.25f, 1, 0.7f).SetEase(Ease.InOutElastic);;
    }
}
