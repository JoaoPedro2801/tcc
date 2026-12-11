using UnityEngine;

public class BoatController : MonoBehaviour
{
    [Header("Component References")]
    public Rigidbody rb;
    public ParticleSystem foam;
    //public AudioManager audioManager;

    [Header("Movement & Tuning")]
    [Tooltip("The force applied for forward/backward movement.")]
    public float speed = 2000f;
    [Tooltip("The rotational force applied for steering.")]
    public float steerSpeed = 100f;
    [Tooltip("A lower center of mass makes the boat more stable.")]
    public Vector3 centerOfMass = new Vector3(0, -0.5f, 0);

    // Private variables to hold player input
    private float verticalInput;
    private float horizontalInput;

    void Start()
    {
        // Get the Rigidbody and set its center of mass correctly
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = centerOfMass;
    }

    void Update()
    {
        // --- READ INPUT ---
        // It's best practice to read input in Update() to catch every frame.
        verticalInput = Input.GetAxis("Vertical");
        horizontalInput = Input.GetAxis("Horizontal");

        // --- HANDLE VISUALS & SOUND ---
        // These are not physics, so they can run in Update()
    }

    void FixedUpdate()
    {
        // --- APPLY PHYSICS ---
        // All physics actions should be in FixedUpdate() for stability.
        ApplyMovementForce();
        ApplySteeringForce();
    }

    void ApplyMovementForce()
    {
        // Use AddForce to move the boat in a physically realistic way.
        // We flatten the forward vector to prevent the boat from flying.
        Vector3 forceDirection = transform.forward;
        forceDirection.y = 0;
        rb.AddForce(forceDirection.normalized * verticalInput * speed);
    }

    void ApplySteeringForce()
    {
        // Use AddTorque to rotate the boat correctly with physics.
        rb.AddTorque(transform.up * horizontalInput * steerSpeed);
    }

    public float GetVelocity()
    {
        return rb.velocity.magnitude;
    }
}