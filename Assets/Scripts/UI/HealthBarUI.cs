using UnityEngine;
using DG.Tweening;
public class HealthBarUI : MonoBehaviour
{
    [SerializeField] private float healthChangeDuration = 0.15f;
    private RectTransform fillTransform;
    void Awake()
    {
        fillTransform = transform.Find("FillImage").GetComponent<RectTransform>();
    }
    void OnDisable()
    {   
        fillTransform.DOKill();
    }
    public void UpdateHealthBarUI(float healthPercentage)
    {   
        fillTransform.DOKill();
        fillTransform.DOScaleX(healthPercentage, healthChangeDuration).SetEase(Ease.OutCubic);
    }
}
