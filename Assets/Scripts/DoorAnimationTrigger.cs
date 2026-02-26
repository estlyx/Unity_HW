using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorAnimationTrigger : MonoBehaviour
{
    [SerializeField] private Animator _animator;
    [SerializeField] private string _openTriggerName = "OpenDoor";
    [SerializeField] private string _closeTriggerName = "CloseDoor";

    private void Awake()
    {
        if (_animator == null)
        {
            _animator = GetComponent<Animator>();
        }
    }

    public void OpenDoor()
    {
        _animator.SetTrigger(_openTriggerName);
    }

    public void CloseDoor()
    {
        _animator.SetTrigger(_closeTriggerName);
    }
}
