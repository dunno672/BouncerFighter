using Kadinche.Kassets.Variable;
using UnityEngine;
using DG.Tweening;
using System;
public class HealthBarUI : MonoBehaviour
{
    [SerializeField] private FloatVariable healthPercentage;
    [SerializeField] private RectTransform fillTransform;
    [SerializeField] private float healthChangeDuration = 0.2f;
    private IDisposable healthSubscription;
    void OnEnable()
    {
        healthSubscription = healthPercentage.Subscribe(UpdateHealthUI, true);
    }
    void OnDisable()
    {   
        fillTransform.DOKill();
        healthSubscription?.Dispose();
    }
    public void UpdateHealthUI()
    {   
        fillTransform.DOKill();
        fillTransform.DOScaleX(healthPercentage.Value, healthChangeDuration).SetEase(Ease.OutCubic);
    }
}
