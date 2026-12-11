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
    
    private Vector2 rawMovement;
    private bool mushShot;

    private void Awake()
    {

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
        shot.action.performed += OnShot;
        shot.action.canceled += OnShot;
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
        shot.action.performed -= OnShot;
        shot.action.canceled -= OnShot;
    }

    // Update is called once per frame
    void Update()
    {
        if (mushShot)
        {
            mushShot = false;
            Instantiate(shotPrefab, transform.position, Quaternion.identity);
        }
    }

    private void OnMove(InputAction.CallbackContext ctx)
    {
        rawMovement = ctx.ReadValue<Vector2>();
    }

    private void OnShot(InputAction.CallbackContext ctx)
    {
        mushShot = true;
    }

}
