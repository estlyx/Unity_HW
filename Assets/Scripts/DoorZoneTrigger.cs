using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorZoneTrigger : MonoBehaviour
{
    [SerializeField] private DoorAnimationTrigger _door;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _door.OpenDoor();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _door.CloseDoor();
        }
    }
}
