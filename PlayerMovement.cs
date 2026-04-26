using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    public Transform cameraPivot;

    [Header("Movement")]
    public float walkSpeed = 5f;
    public float sprintSpeed = 8f;
    public float crouchSpeed = 3f;
    public float jumpHeight = 1.5f;
    public float gravity = -20f;

    [Header("Mouse Look")]
    public float mouseSensitivity = 2.5f;
    public float maxLookAngle = 85f;

    [Header("Crouch")]
    public float standHeight = 1.8f;
    public float crouchHeight = 1.1f;
    public float crouchSpeedSmooth = 10f;

    private CharacterController controller;
    private Vector3 velocity;
    private float pitch;
    private float targetHeight;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        targetHeight = standHeight;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        Look();
        Move();
        HandleCrouch();
    }

    void Look()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        transform.Rotate(Vector3.up * mouseX);

        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, -maxLookAngle, maxLookAngle);

        if (cameraPivot != null)
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    void Move()
    {
        bool grounded = controller.isGrounded;

        if (grounded && velocity.y < 0)
            velocity.y = -2f;

        float speed = walkSpeed;

        if (Input.GetKey(KeyCode.LeftShift))
            speed = sprintSpeed;

        if (Input.GetKey(KeyCode.LeftControl))
            speed = crouchSpeed;

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move.normalized * speed * Time.deltaTime);

        if (Input.GetButtonDown("Jump") && grounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void HandleCrouch()
    {
        if (Input.GetKey(KeyCode.LeftControl))
            targetHeight = crouchHeight;
        else
            targetHeight = standHeight;

        controller.height = Mathf.Lerp(controller.height, targetHeight, Time.deltaTime * crouchSpeedSmooth);
        controller.center = new Vector3(0, controller.height / 2f, 0);

        if (cameraPivot != null)
        {
            Vector3 pos = cameraPivot.localPosition;
            float targetY = controller.height - 0.15f;
            pos.y = Mathf.Lerp(pos.y, targetY, Time.deltaTime * crouchSpeedSmooth);
            cameraPivot.localPosition = pos;
        }
    }
}
