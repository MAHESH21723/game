using UnityEngine;

// Drives the truck: W/S or Up/Down to go forward and back, A/D or Left/Right to steer.
// Movement goes through the Rigidbody so the truck pushes crates and barrels out of the way.
public class PlayerController : MonoBehaviour
{
    public float maxSpeed = 22f;      // metres per second
    public float acceleration = 14f;
    public float turnSpeed = 70f;     // degrees per second at full speed

    public float Speed { get; private set; }

    private Rigidbody body;
    private float horizontalInput;
    private float verticalInput;

    void Start()
    {
        body = GetComponent<Rigidbody>();
        // Keep the truck upright when it hits things.
        body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        body.interpolation = RigidbodyInterpolation.Interpolate;
    }

    void Update()
    {
        bool canDrive = GameManager.Instance == null || GameManager.Instance.IsPlaying;
        horizontalInput = canDrive ? Input.GetAxis("Horizontal") : 0f;
        verticalInput = canDrive ? Input.GetAxis("Vertical") : 0f;
    }

    void FixedUpdate()
    {
        // Speed up or slow down smoothly towards the target speed.
        float target = verticalInput * maxSpeed;
        float rate = Mathf.Abs(target) > Mathf.Abs(Speed) ? acceleration : acceleration * 1.6f;
        Speed = Mathf.MoveTowards(Speed, target, rate * Time.fixedDeltaTime);

        // Steering only works while moving, like a real vehicle.
        float steer = horizontalInput * turnSpeed * Mathf.Clamp(Speed / 8f, -1f, 1f) * Time.fixedDeltaTime;
        body.MoveRotation(body.rotation * Quaternion.Euler(0f, steer, 0f));
        body.MovePosition(body.position + transform.forward * Speed * Time.fixedDeltaTime);
    }

    public void Stop()
    {
        Speed = 0f;
    }
}
