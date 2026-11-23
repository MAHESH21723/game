using UnityEngine;
using UnityEngine.Serialization;

// Follows the truck from behind. Press C to switch to the driver's view.
public class FollowCamera : MonoBehaviour
{
    [FormerlySerializedAs("Follwing")]
    public GameObject target;

    private Vector3 chaseOffset = new Vector3(0f, 8f, -15f);
    private Vector3 driverOffset = new Vector3(0f, 4.2f, 1.2f);
    private bool driverView;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C)) driverView = !driverView;
    }

    void LateUpdate()
    {
        if (target == null) return;
        Transform t = target.transform;
        // Only follow the truck's turning (yaw), so bumps don't shake the camera.
        Quaternion yaw = Quaternion.Euler(0f, t.eulerAngles.y, 0f);

        if (driverView)
        {
            transform.position = t.position + yaw * driverOffset;
            transform.rotation = yaw * Quaternion.Euler(6f, 0f, 0f);
        }
        else
        {
            Vector3 wanted = t.position + yaw * chaseOffset;
            transform.position = Vector3.Lerp(transform.position, wanted, 1f - Mathf.Exp(-6f * Time.deltaTime));
            transform.rotation = Quaternion.LookRotation(t.position + Vector3.up * 2.5f + yaw * Vector3.forward * 6f - transform.position);
        }
    }

    public void SnapToTarget()
    {
        if (target == null) return;
        Quaternion yaw = Quaternion.Euler(0f, target.transform.eulerAngles.y, 0f);
        transform.position = target.transform.position + yaw * chaseOffset;
        LateUpdate();
    }
}
