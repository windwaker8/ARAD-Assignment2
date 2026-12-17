using UnityEngine;

public class PlayerController : MonoBehaviour
{   
    [SerializeField] private float speed = 1f;
    private FixedJoystick joystick;
    private Rigidbody rb;
    
    private void OnEnable()
    {
        joystick = FindFirstObjectByType<FixedJoystick>();
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {   // Check if joystick and rb are not null to avoid NullReferenceException
        if (joystick == null || rb == null) return;
        float xVal = joystick.Horizontal;
        float yVal = joystick.Vertical;
        

    
        Vector3 movement = new Vector3(xVal, yVal, 0f);
        

        
    
        rb.linearVelocity = movement * speed;
        
        
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
