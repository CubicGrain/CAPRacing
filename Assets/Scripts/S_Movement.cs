using UnityEngine;
using UnityEngine.InputSystem;

public class S_Movement : MonoBehaviour
{
    public Vector2 moveVector;
    public int speedModifier = 2;
    private Rigidbody body;
    public Transform visualBody;
    public float rotationSpeed = 0.5f;
    public float rotationAmount = 0f;

    void Start()
    {  
        body = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Directional movement
        body.AddForce(transform.forward * (moveVector.y * speedModifier));
        body.AddForce(transform.right * (moveVector.x * speedModifier));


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
        visualBody.position = transform.position;
    }

    public void OnMovement(InputValue value)
    {
        moveVector = value.Get<Vector2>();
        // Y is forward/back
        // X is right/left
    }
}
