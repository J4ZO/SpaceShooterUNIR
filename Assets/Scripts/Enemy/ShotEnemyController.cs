using System.Collections;
using UnityEngine;

public class ShotEnemyController : EnemyController
{
    [Header("Prefabs")]
    [SerializeField] private GameObject shotPrefab;

    [Header("Shot")] 
    [SerializeField] private Transform shotPosition;
    [SerializeField] private float shotDelay;
    
    private bool mushShot;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(InstantiateCoroutine());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    IEnumerator InstantiateCoroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(shotDelay);
            Instantiate(shotPrefab, shotPosition.position, Quaternion.identity);
        }
    }
    
    
}
