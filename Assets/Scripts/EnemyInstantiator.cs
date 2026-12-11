using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EnemyInstantiator : MonoBehaviour
{
    [SerializeField] private List<GameObject> enemyPrefab;

    [SerializeField] private float delay;
    
    [Header("Positions")]
    [SerializeField] private Transform topLeft;
    [SerializeField] private Transform topRight;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(InstantiateCoroutine(0));
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator InstantiateCoroutine(int index)
    {
        while (true)
        {
            yield return new WaitForSeconds(delay);
            float randX = Random.Range(topLeft.position.x, topRight.position.x);
            float randY = Random.Range(topLeft.position.y, topRight.position.y);

            Vector3 instatiantePosition = new Vector3(randX, randY, 0f);
            Instantiate(enemyPrefab[index], instatiantePosition, Quaternion.identity);
        }
    }
}
