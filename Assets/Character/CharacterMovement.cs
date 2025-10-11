using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterMovement : MonoBehaviour
{
    private Character character;

    [SerializeField]
    private MovementType movementType;

    private float currentSpeed;
    private CharacterController charController;

    private float forwardInput, horizontalInput;

    //private bool isGrounded;
    private Vector3 initialVel;

    [SerializeField]
    private float gravity = -9.81f;

    [SerializeField]
    private float jumpHeight = 2f;

    private float aerialHeight = 0f;

    //#region GroundCheck
    //[SerializeField]
    //private Transform groundCheck;
    //private float groundDistance = 0.4f;

    //[SerializeField]
    //private LayerMask groundMask;
    //#endregion

    void Awake()
    {
        charController = GetComponent<CharacterController>();
    }


    // Start is called before the first frame update
    void Start()
    {

        character = GetComponent<Character>();
        currentSpeed = character.GetCurrentSpeed();

        if(movementType == MovementType.Aerial)
        {
            aerialHeight = 1.0f;

            transform.position = new Vector3(transform.position.x, aerialHeight, transform.position.z);
            //initialVel.y = aerialHeight;
        }
    }

    // Update is called once per frame
    void Update()
    {
        Movement();

        if (Input.GetButtonDown("Jump"))
        {
            Jump();
        }

    }

    void Movement()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        forwardInput = Input.GetAxis("Vertical");


        Vector3 dir = new Vector3(horizontalInput, 0f, forwardInput);

        if (dir.magnitude >= 0.1f)
        {
            charController.Move(dir.normalized * currentSpeed * Time.deltaTime);
        }

        if(movementType == MovementType.Grounded)
        {
            if (charController.isGrounded && initialVel.y < 0)
            {
                initialVel.y = -2f;
            }


            //transform.LookAt(transform.position + dir);


            initialVel.y += (gravity * Time.deltaTime);
            charController.Move(initialVel * Time.deltaTime);
        }
        

    }

    void Jump()
    {
        if (charController.isGrounded && movementType == MovementType.Grounded)
        {
            initialVel.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }

    void Boost()
    {

    }
}
