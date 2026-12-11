using System.Collections;
using UnityEngine;

public class ShotEnemyController : EnemyController
{
    [Header("Prefabs")]
    [SerializeField] protected GameObject shotPrefab;

    [Header("Shot")] 
    [SerializeField] private Transform shotPosition;
    [SerializeField] protected float shotDelay;
    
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
            Instantiate(shotPrefab, shotPosition.position, shotPosition.rotation);
        }
    }
    
    
}
