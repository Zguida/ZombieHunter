using System;
using TMPro;
using UnityEngine;

public class HealthUI : MonoBehaviour
{
    private double _health = 100;
    [SerializeField] private TextMeshProUGUI healthText;
    
    private void Start()
    {
        healthText.text = "HEALTH " + $"<size=200%> {_health}";
    }

    public void ModifyHealth(double newHealth)
    {
        healthText.text = "HEALTH " + $"<size=200%> {newHealth}";
    }
}
