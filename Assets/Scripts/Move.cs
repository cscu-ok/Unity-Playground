using UnityEngine;

public class Move : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 10f; // Movement speed 
    public float acceleration = 15f; //How fast we ramp up to full speed
    public float decleration = 20f; //How fast we ramp DOWN when no input (higher = snappier stop)

    private Vector3 currentVelocity = Vector3.zero;

    //Raw input - get axis raw returns exactly -1, 0 , or 1 with no unity smoothing
    private Vector2 inputMovement;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true; //dont want physics to rotate us
    }

    void Update()
    {
        //read input
        inputMovement.x = Input.GetAxisRaw("Horizontal");
        inputMovement.y = Input.GetAxisRaw("Vertical");
    }

    void FixedUpdate()
    {
        Vector3 targetDirection = (Vector3.right * inputMovement.x + Vector3.forward * inputMovement.y).normalized;

        Vector3 targetVelocity = targetDirection * moveSpeed;
        float rate = (targetDirection == Vector3.zero) ? decleration : acceleration;

        currentVelocity = Vector3.MoveTowards(currentVelocity, targetVelocity, rate*Time.fixedDeltaTime);

        rb.MovePosition(rb.position + currentVelocity * Time.fixedDeltaTime); 
    }

    public void BounceUp(float force){
        // kill all horizontal momentum
        currentVelocity = Vector3.zero;
        rb.linearVelocity = Vector3.zero; 
        rb.AddForce(Vector3.up * force, ForceMode.Impulse);
    }


    
}
