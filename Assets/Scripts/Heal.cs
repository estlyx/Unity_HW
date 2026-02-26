using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Heal : MonoBehaviour
{
    public void HealPlayer()
    {
        if (GameManager.Instance.coins >= 5)
        {
            GameManager.Instance.playerHealth = 10;
            GameManager.Instance.coins -= 5;
            Debug.Log($"Player healed, left coins: {GameManager.Instance.coins}");
            CoinCounterUI.Instance.UpdateCoinText();
            HealthCounterUI.Instance.UpdateHealthText();
        }
    }
}
