using System;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] protected float speed = -10f;
    [SerializeField] protected float lifeTime = 10f;
    
    [Header("Health")]
    [SerializeField] protected float maxHealth;
    [SerializeField] protected float currentHealth;
    [SerializeField] protected float damageCollisionValue = 10f;
    [SerializeField] protected float damageBulletsValue = 10f;

    protected void Awake()
    {
        currentHealth = maxHealth;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    // Update is called once per frame
    protected void Update()
    {
        transform.position += Vector3.up * (Time.deltaTime * speed);
    }

    protected void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Destroy(gameObject);
            other.GetComponent<PlayerController>().ReduceHealth(damageCollisionValue);
        }


        if (other.CompareTag("BulletPlayer"))
        {
            currentHealth -= damageBulletsValue;
            
            if (currentHealth <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}
