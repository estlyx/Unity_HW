using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimedSpawner : MonoBehaviour
{
    [SerializeField] private GameObject _prefab;
    [SerializeField] private float _interval = 2f;
    [SerializeField] private int _maxAlive = 10;
    [SerializeField] private float _radius = 5f;

    private int aliveCount = 0;

    private void Start()
    {
        InvokeRepeating(nameof(Spawn), 1f, _interval);
    }

    private void Spawn()
    {
        if(aliveCount >= _maxAlive)
            return;
        
        Vector3 randomPos = transform.position + new Vector3(Random.Range(-_radius, _radius), 1f, Random.Range(-_radius, _radius));
        GameObject obj = Instantiate(_prefab, randomPos, _prefab.transform.rotation);
        aliveCount++;

        Destroy(obj, 8f);
        Invoke(nameof(DecrementAlive), 8f);
    }

    private void DecrementAlive()
    {
        aliveCount = Mathf.Max(0, aliveCount - 1);
    }
}
