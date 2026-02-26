using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public int coins = 0;
    public int playerHealth = 10;

    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void AddCoin(int amount)
    {
        coins += amount;
        Debug.Log("Coins: " + coins);
    }

    public void DecreaseHelath(int amount)
    {
        playerHealth -= amount;
        Debug.Log($"Player lost {amount} health");
    }

    public void ResetParams()
    {
        coins = 0;
        playerHealth = 10;
    }
}
