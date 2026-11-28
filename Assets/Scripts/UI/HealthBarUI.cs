using Kadinche.Kassets.Variable;
using UnityEngine;
using DG.Tweening;
public class HealthBarUI : MonoBehaviour
{
    [SerializeField] private FloatVariable healthPercentage;
    [SerializeField] private RectTransform fillTransform;
    [SerializeField] private float healthChangeDuration = 0.2f;
    private float currentHealthPercentage;
    void Awake()
    {
        currentHealthPercentage = healthPercentage.Value;
    }
    public void UpdateHealthUI()
    {   
        if (currentHealthPercentage == healthPercentage.Value) return;
        fillTransform.DOScaleX(healthPercentage.Value, healthChangeDuration);
    }
}
