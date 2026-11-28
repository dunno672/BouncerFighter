using Kadinche.Kassets.Variable;
using UnityEngine;
using DG.Tweening;
using System;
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
    public void UpdateHealthUI(float healthPercentage)
    {   
        fillTransform.DOKill();
        fillTransform.DOScaleX(healthPercentage, healthChangeDuration).SetEase(Ease.OutCubic);
    }
}
