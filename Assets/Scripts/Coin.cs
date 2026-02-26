using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coin : MonoBehaviour
{

    private void OnTriggerEnter(Collider other)
    {
        if(!other.CompareTag("Player"))
            return;
        Debug.Log("Coin collected");
        GameManager.Instance.AddCoin(1);
        CoinCounterUI.Instance.UpdateCoinText();
        Destroy(gameObject);

        // Load another scene if all coins collected
        var coins = GameObject.FindGameObjectsWithTag("Coin");
        if (coins.Length == 1)
        {
            Debug.Log("All coins collected");
            SceneLoader.Instance.LoadSceneByName("Level01");
        }
    }
}
