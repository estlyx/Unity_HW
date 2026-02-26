using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CoinCounterUI : MonoBehaviour
{
    public static CoinCounterUI Instance;

    [SerializeField] private TextMeshProUGUI coinText;

    public void Start()
    {
        UpdateCoinText();
    }

    private void Awake()
    {
        Instance = this;
    }

    public void UpdateCoinText()
    {
        coinText.text = $"Coins: {GameManager.Instance.coins}";
    }
}
