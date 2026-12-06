using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();        
    }

    private void Update()
    {
        
    }

    private void OnMoveUp(InputValue inputValue)
    {
        if (inputValue.isPressed)
        {
            Debug.Log("Move up button pressed.");
        }
        else
        {
            Debug.Log("Move up button released.");
        }
    }

    private void OnMoveDown(InputValue inputValue)
    {
        if (inputValue.isPressed)
        {
            Debug.Log("Move down button pressed.");
        }
        else
        {
            Debug.Log("Move down button released.");
        }
    }
}
