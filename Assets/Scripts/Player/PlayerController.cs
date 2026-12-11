using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("InputActions")] [SerializeField]
    private InputActionReference move;

    [SerializeField] private InputActionReference shot;
    [SerializeField] private InputActionReference bomb;

    [Header("Prefabs")]
    [SerializeField] private GameObject shotPrefab;

    [Header("References")] 
    [SerializeField] private Transform shotPosition;

    [Header("Variables")] 
    [SerializeField] private float speed;
    [SerializeField] private float maxHealth;
    [SerializeField] private float currentHealth;
    
    
    private Vector2 rawMovement;
    private bool mushShot;

    private void Awake()
    {
        currentHealth  = maxHealth;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    private void OnEnable()
    {
        move.action.Enable();
        shot.action.Enable();
        bomb.action.Enable();

        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;

        shot.action.started += OnShot;
    }

    private void OnDisable()
    {
        move.action.Disable();
        shot.action.Disable();
        bomb.action.Disable();

        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;
        
        shot.action.started -= OnShot;
    }

    // Update is called once per frame
    void Update()
    {
        if (mushShot)
        {
            mushShot = false;
            Instantiate(shotPrefab, shotPosition.position, Quaternion.identity);
        }
        
        transform.position += new Vector3(rawMovement.x, rawMovement.y, 0) * (Time.deltaTime * speed);
    }

    private void OnMove(InputAction.CallbackContext ctx)
    {
        rawMovement = ctx.ReadValue<Vector2>();
    }

    private void OnShot(InputAction.CallbackContext ctx)
    {
        mushShot = true;
        AudioManager.Instance.PlayClip(3,0.5f);
    }

    public void ReduceHealth(float amount)
    {
        currentHealth -= amount;

        if (currentHealth <= 0)
        {
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("BulletEnemy"))
        {
            ReduceHealth(10f);
        }
    }
}
