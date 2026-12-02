using UnityEngine;
using TMPro;
public class HealthTextUI : MonoBehaviour
{   
    private TextMeshProUGUI healthText;
    private void Awake()
    {
        healthText = GetComponentInChildren<TextMeshProUGUI>();
    }
     public void UpdateHealthTextUI(int currentHealth)
    {   
        healthText.text = currentHealth.ToString();
    }
}
