using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private CharacterController controller;
    public float moveSpeed = 5f;
    public float jumpForce = 8f;
    public float gravity = -9.81f;

    private Vector3 moveDirection;
    private float verticalVelocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // Ground Check (simplified for demonstration)
        bool isGrounded = controller.isGrounded;
        if (isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f; // Small downward force to keep grounded
        }

        // Horizontal Movement
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");
        moveDirection = transform.right * horizontalInput + transform.forward * verticalInput;
        moveDirection *= moveSpeed;

        // Jumping
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            verticalVelocity = jumpForce;
        }

        // Apply Gravity
        verticalVelocity += gravity * Time.deltaTime;
        moveDirection.y = verticalVelocity;

        // Move the Character
        controller.Move(moveDirection * Time.deltaTime);
    }
}
