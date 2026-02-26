using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BarrierCollision : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.DecreaseHelath(1);
            HealthCounterUI.Instance.UpdateHealthText();

            if (GameManager.Instance.playerHealth <= 0)
            {
                SceneLoader.Instance.GameOver();
            }
        }
    }
}
