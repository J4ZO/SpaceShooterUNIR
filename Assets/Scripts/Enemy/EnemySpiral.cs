using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpiral : ShotEnemyController
{
    [SerializeField] private List<Transform> shotPositions;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(InstantiateCoroutine());
        Destroy(gameObject, lifeTime);
    }
    
    
    IEnumerator InstantiateCoroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(shotDelay);
            foreach (var shotPos in shotPositions)
            {
                Instantiate(shotPrefab, shotPos.position, Quaternion.identity);
            }
        }
    }
}
