using UnityEngine;

public class AdvancedCameraController : MonoBehaviour
{
    public Transform playerBody;
    public float mouseSensitivity = 120f;
    public float smoothTime = 0.03f;
    public float verticalLimit = 85f;
    public float tiltAmount = 5f; // tilt during strafing

    float xRotation = 0f;

    Vector2 currentMouseDelta;
    Vector2 currentMouseDeltaVelocity;

    void Start()
    {
        if (playerBody == null && transform.parent != null) playerBody = transform.parent;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        currentMouseDelta = Vector2.SmoothDamp(currentMouseDelta, new Vector2(mouseX, mouseY), ref currentMouseDeltaVelocity, smoothTime);

        xRotation -= currentMouseDelta.y;
        xRotation = Mathf.Clamp(xRotation, -verticalLimit, verticalLimit);

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        playerBody.Rotate(Vector3.up * currentMouseDelta.x);

        // subtle tilt during strafing
        float strafe = Input.GetAxis("Horizontal");
        float targetTilt = -strafe * tiltAmount;
        float currentZ = Mathf.LerpAngle(transform.localEulerAngles.z, targetTilt, Time.deltaTime * 6f);
        Vector3 e = transform.localEulerAngles;
        e.z = currentZ;
        transform.localEulerAngles = e;
    }
}
