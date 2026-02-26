using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [SerializeField] private GameObject _coinPrefab;
    [SerializeField] private int _count = 10;
    [SerializeField] private float _radius = 10f;

    private void Start()
    {
        for (int i = 0; i < _count; i++)
        {
            Vector3 randomPos = transform.position + new Vector3(Random.Range(-_radius, _radius), 1f, Random.Range(-_radius, _radius));
            Instantiate(_coinPrefab, randomPos, _coinPrefab.transform.rotation);
        }
    }
}
