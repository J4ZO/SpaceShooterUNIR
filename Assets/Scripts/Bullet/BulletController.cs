using UnityEngine;

public class BulletController : MonoBehaviour
{
    [SerializeField] private float speed;

    [SerializeField] private float lifeTime = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += transform.right  * (Time.deltaTime * speed);
    }
}
