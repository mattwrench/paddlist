using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5.5f;

    private Rigidbody2D rb;

    private Vector2 direction;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        direction = Vector2.zero;
    }

    private void Update()
    {
        rb.linearVelocity = direction * moveSpeed;
    }

    private void OnMoveUp(InputValue inputValue)
    {
        if (inputValue.isPressed)
        {
            Debug.Log("Move up button pressed.");
            direction.y += 1;
        }
        else
        {
            Debug.Log("Move up button released.");
            direction.y -= 1;
        }
    }

    private void OnMoveDown(InputValue inputValue)
    {
        if (inputValue.isPressed)
        {
            Debug.Log("Move down button pressed.");
            direction.y -= 1;
        }
        else
        {
            Debug.Log("Move down button released.");
            direction.y += 1;
        }
    }
}
