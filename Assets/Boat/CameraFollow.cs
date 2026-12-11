using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform boat;

    [Header("Camera Settings")]
    public float followDistance = 10f;   // Distance behind the boat
    public float followHeight = 5f;      // Height above the boat
    public float rotationSpeed = 3f;     // Speed of mouse-based rotation
    public float smoothSpeed = 0.1f;     // Smoothing factor for movement
    public float rotationDamping = 2f;   // Damping for smoother rotation

    [Header("Mouse Look Limits")]
    public float minYAngle = -10f;  // Minimum vertical angle (prevent going underwater)
    public float maxYAngle = 60f;   // Maximum vertical angle (allow top-down view)
    public float maxXOffset = 3f;   // Sideways movement limit

    private Vector3 velocity = Vector3.zero;
    private float rotationX = 20f;  // Vertical rotation (tilt)
    private float rotationY = 0f;   // Horizontal rotation (yaw)
    private float xOffset = 0f;     // Sideways movement

    void Start()
    {
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
    }

    void Update()
    {
        // Mouse input for rotation
        float mouseX = Input.GetAxis("Mouse X") * rotationSpeed;
        float mouseY = Input.GetAxis("Mouse Y") * rotationSpeed;

        rotationY += mouseX;
        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, minYAngle, maxYAngle); // Clamp vertical angle

        // Sideways movement using Q and E
        if (Input.GetKey(KeyCode.Q)) xOffset -= Time.deltaTime * 5f;
        if (Input.GetKey(KeyCode.E)) xOffset += Time.deltaTime * 5f;
        xOffset = Mathf.Clamp(xOffset, -maxXOffset, maxXOffset); // Limit sideways movement
    }

    void LateUpdate()
    {
        if (!boat) return;

        // Camera rotation based on mouse input
        Quaternion rotation = Quaternion.Euler(rotationX, rotationY, 0);

        // Calculate desired position behind the boat
        Vector3 desiredPosition = boat.position - (rotation * Vector3.forward * followDistance) 
                                  + (Vector3.up * followHeight) 
                                  + (boat.right * xOffset);  // Apply sideways movement

        // Smoothly move the camera to the desired position
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, smoothSpeed);

        // Rotate to always look at the boat's forward direction smoothly
        Quaternion desiredRotation = Quaternion.LookRotation(boat.position - transform.position + Vector3.up * 2f);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, Time.deltaTime * rotationDamping);
    }
}
