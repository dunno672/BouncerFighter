using UnityEngine;
using DG.Tweening;
public class FighterUI : MonoBehaviour
{
    private HealthBarUI healthBarUI;
    private HealthTextUI healthTextUI;
    void Awake()
    {
        healthBarUI = transform.GetComponentInChildren<HealthBarUI>();
        healthTextUI = transform.GetComponentInChildren<HealthTextUI>();
    }
    public void UpdateHealthUI(float healthPercentage, int currentHealth)
    {   
        healthTextUI.UpdateHealthTextUI(currentHealth);
        healthBarUI.UpdateHealthBarUI(healthPercentage);
    }
    public void HideFighterUI()
    {
        healthBarUI.gameObject.SetActive(false);
        healthTextUI.gameObject.SetActive(false);
    }
}
