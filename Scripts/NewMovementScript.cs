using UnityEngine;
using UnityEngine.InputSystem;

public class NewMovementScript : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    private Rigidbody2D rb;
    private Vector2 inputVector;

    //awake is called first
    private void Awake()
    {
        //gets the rigidbody and sets as variable
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        //runs the function that moves the character
        F_UpdateCharacterMovement();
    }

    private void F_UpdateCharacterMovement()
    {
        //if inputVector is greater than zero, add force to the player
        if (inputVector != Vector2.zero)
        {
            rb.AddForce(inputVector * speed);
        }

        //if inputVector is greater than zero, interpolate player rotation to the forward vector of the rigidbody
        if (rb.linearVelocity != Vector2.zero)
        {
            rb.MoveRotation(Mathf.Atan2(rb.linearVelocity.y, rb.linearVelocity.x) * Mathf.Rad2Deg);
        }
    }

    //unity events for each input action set in the "Player Input" component
    public void OnJoystickEvent(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            inputVector = context.ReadValue<Vector2>();
        }
        if (context.canceled)
        {
            inputVector = context.ReadValue<Vector2>();
        }
    }
}
