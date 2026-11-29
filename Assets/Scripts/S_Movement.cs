using UnityEngine;
using UnityEngine.InputSystem;

public class S_Movement : MonoBehaviour
{
    public Vector2 moveVector;
    private int speedModifier;
    public int originalSpeedModifier = 2;
    private Rigidbody body;
    public Transform visualBody;
    public float rotationSpeed = 0.5f;
    public float rotationAmount = 0f;
    public float maxForwardsSpeed = 20f;
    public float maxSidewaysSpeed = 10f;
    public float meshYOffset = 0.9f;
    public float groundDistance = 0.8f;

    void Start()
    {  
        body = GetComponent<Rigidbody>();
        speedModifier = originalSpeedModifier;
    }

    void Update()
    {
        if(GroundCheck())
        {
            speedModifier = originalSpeedModifier;
        }
        else
        {
            speedModifier = originalSpeedModifier / 2;
        }
        // Directional movement
        body.AddForce(transform.forward * (moveVector.y * speedModifier));
        body.AddForce(transform.right * (moveVector.x * speedModifier));

        body.linearVelocity = new Vector3(Mathf.Clamp(body.linearVelocity.x, -maxSidewaysSpeed, maxSidewaysSpeed), body.linearVelocity.y, Mathf.Clamp(body.linearVelocity.z, -maxForwardsSpeed, maxForwardsSpeed));

        // Rotating the visual body
        if (moveVector.x == 0)
        {
            rotationAmount = 0;
            
            if (visualBody.rotation.y > 0)
            {
                rotationAmount = -1/5f;
                visualBody.Rotate(0, rotationAmount, 0);

                if (visualBody.rotation.y < 0)
                {
                    visualBody.rotation = new Quaternion(visualBody.rotation.x, 0, visualBody.rotation.z, visualBody.rotation.w);
                }
            }
            if (visualBody.rotation.y < 0)
            {
                rotationAmount = 1/5f;
                visualBody.Rotate(0, rotationAmount, 0);

                if (visualBody.rotation.y > 0)
                {
                    visualBody.rotation = new Quaternion(visualBody.rotation.x, 0, visualBody.rotation.z, visualBody.rotation.w);
                }
            }
        }
        else
        {
            rotationAmount = moveVector.x / 5f;
            visualBody.Rotate(0, rotationAmount, 0);
        }

        // Clamps
        if (visualBody.rotation.y > 0.45)
        {
            visualBody.rotation = new Quaternion(visualBody.rotation.x, 0.45f, visualBody.rotation.z, visualBody.rotation.w);
        }
        else if (visualBody.rotation.y < -0.45)
        {
            visualBody.rotation = new Quaternion(visualBody.rotation.x, -0.45f, visualBody.rotation.z, visualBody.rotation.w);
        }

        // Keep the body on top of the car
        visualBody.position = transform.position + new Vector3(0,meshYOffset,0);
        visualBody.rotation = new Quaternion(transform.rotation.x, visualBody.rotation.y, transform.rotation.z, transform.rotation.w);
    }

    public void OnMovement(InputValue value)
    {
        moveVector = value.Get<Vector2>();
        // Y is forward/back
        // X is right/left
    }

    private bool GroundCheck()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.down), out hit, Mathf.Infinity))
        {
            if (hit.distance < groundDistance)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        else
        {
            return false;
        }
    }
}
