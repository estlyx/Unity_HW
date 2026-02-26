using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class HealthCounterUI : MonoBehaviour
{
    public static HealthCounterUI Instance;

    [SerializeField] private TextMeshProUGUI healthText;

    public void Start()
    {
        UpdateHealthText();
    }

    private void Awake()
    {
        Instance = this;
    }

    public void UpdateHealthText()
    {
        healthText.text = $"Health: {GameManager.Instance.playerHealth}";
    }
}
