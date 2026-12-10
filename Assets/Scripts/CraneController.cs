using System;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.GraphicsBuffer;

public class CraneController : MonoBehaviour
{
    private float turnSpeed = 15.0f;
    private float driveSpeed = 15.0f;


    public Transform craneArm; // Reference to the crane arm transform
    public float armSpeed = 10f; // Speed at which the arm moves


    public float armMinZ = -2f;   //Creating range for arm movement so it doesnt go through the crane
    public float armMaxZ = 6f;
    public Transform hook;
    public float hookSpeed = 2f; // Speed at which the hook moves

    public bool hookUp = true; // Boolean to track hook position

    public float hookMinHeight = 1f; // Minimum height of the hook
    public float hookMaxHeight = 5f; // Maximum height of the hook

    public Vector2 xBounds = new Vector2(-56f, 72f);// Bounds so crane doesnt fall of the island
    public Vector2 zBounds = new Vector2(-60f, 28f);

    private Rigidbody rb;
    private float moveInput;
    private float turnInput;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        // Read driving inputs every frame so they stay responsive
        moveInput = Input.GetAxis("Vertical");
        turnInput = Input.GetAxis("Horizontal");

        float swing = 0f;
        if (Input.GetKey(KeyCode.Q)) swing = -1f;
        else if (Input.GetKey(KeyCode.E)) swing = 1f;

        Vector3 armPosition = craneArm.localPosition;
        armPosition.z = Mathf.Clamp(armPosition.z + swing * armSpeed * Time.deltaTime, armMinZ, armMaxZ);
        craneArm.localPosition = armPosition;


        if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift))

        {
            hookUp = !hookUp; // flips it from current state to the other
        }

        Vector3 hookPosition = hook.localPosition; //positionrelativce to rest of crane

        if (hookUp)
        {
            hookPosition.y = Mathf.MoveTowards(hookPosition.y, hookMaxHeight, hookSpeed * Time.deltaTime); //makes sure hook desnt go up forever, moves it up to max height at a certain speed
            hook.localPosition = hookPosition; // sets the hook position to the new position
        }
        else
        {
            hookPosition.y = Mathf.MoveTowards(hookPosition.y, hookMinHeight, hookSpeed * Time.deltaTime); // same as above but moves it down to min height
            hook.localPosition = hookPosition;
        }
    }

    void FixedUpdate()
    {
        // Turn cleanly via MoveRotation
        Quaternion turnRotation = Quaternion.Euler(0f, turnInput * turnSpeed * Time.fixedDeltaTime, 0f);
        rb.MoveRotation(rb.rotation * turnRotation);

        // Drive via velocity so physics collisions stop the crane against kinematic containers
        Vector3 forwardVel = (rb.rotation * Vector3.forward) * (moveInput * driveSpeed);
        rb.linearVelocity = new Vector3(forwardVel.x, rb.linearVelocity.y, forwardVel.z);

        // Clamp within island bounds
        Vector3 clampedPos = rb.position;
        clampedPos.x = Mathf.Clamp(clampedPos.x, xBounds.x, xBounds.y);
        clampedPos.z = Mathf.Clamp(clampedPos.z, zBounds.x, zBounds.y);
        rb.position = clampedPos;
    }
}