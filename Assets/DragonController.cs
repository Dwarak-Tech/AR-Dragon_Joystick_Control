using UnityEngine;

public class DragonController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float speed = 1.0f;
    
    private FixedJoystick fixedJoystick;
    private Rigidbody rb;

    void Start()
    {
        // Automatically finds the joystick inside your Canvas
        fixedJoystick = FindObjectOfType<FixedJoystick>();
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (fixedJoystick == null) return;

        // 1. Get input from the joystick
        float xVal = fixedJoystick.Horizontal;
        float yVal = fixedJoystick.Vertical;

        // 2. Create the movement vector (X and Z plane)
        Vector3 movement = new Vector3(xVal, 0, yVal);
        
        // Apply velocity to the Rigidbody
        rb.linearVelocity = movement * speed;

        // 3. Rotation Logic (The Mathf.Atan2 part)
        // Only rotate if the joystick is being pushed
        if (xVal != 0 || yVal != 0)
        {
            // Calculate the angle based on joystick position
            float targetAngle = Mathf.Atan2(xVal, yVal) * Mathf.Rad2Deg;
            
            // Rotate the dragon's Y-axis to face the flight direction
            transform.rotation = Quaternion.Euler(0, targetAngle, 0);
        }
    }
}