using UnityEngine;


public class CraneController : MonoBehaviour
{
    private float turnSpeed = 20.0f;
    private float driveSpeed = 20.0f;
    public AudioSource audioSource;
    

    public Transform craneArm; // Reference to the crane arm transform
    public float armSpeed = 10f; // Speed at which the arm moves


    public float armMinZ = -2f;   //Creating range for arm movement so it doesnt go through the crane
    public float armMaxZ = 6f;
    public Transform hook;
    public float hookSpeed = 2f; // Speed at which the hook moves

    public float hookMinHeight = 1f; // Minimum height of the hook
    public float hookMaxHeight = 7f; // Maximum height of the hook (increased to clear taller crates)

    public Vector2 xBounds = new Vector2(-56f, 72f);// Bounds so crane doesnt fall of the island
    public Vector2 zBounds = new Vector2(-60f, 28f);

    private Rigidbody rb;
    private float moveInput;
    private float turnInput;
    private float hookInput;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        if (hook == null)
        {
            Debug.LogError("Crane hook has not been assigned!");
        }
    }

    // Update is called once per frame
    void Update()
    {
        // Read driving inputs every frame so they stay responsive
        moveInput = Input.GetAxis("Vertical");
        turnInput = Input.GetAxis("Horizontal");
        bool isMoving = Mathf.Abs(moveInput) > 0.1f || Mathf.Abs(turnInput) > 0.1f;

        if (audioSource != null)
        {
            if (isMoving && !audioSource.isPlaying)
            {
                audioSource.Play();
            }
            else if (!isMoving && audioSource.isPlaying)
            {
                audioSource.Stop();
            }

           
            float targetVolume = isMoving ? Mathf.Max(Mathf.Abs(moveInput), Mathf.Abs(turnInput)) : 0f;
            audioSource.volume = Mathf.Lerp(audioSource.volume, targetVolume, Time.deltaTime * 5f);
        }
        float swing = 0f;
        if (Input.GetKey(KeyCode.Q)) swing = -1f;
        else if (Input.GetKey(KeyCode.E)) swing = 1f;

        Vector3 armPosition = craneArm.localPosition;
        armPosition.z = Mathf.Clamp(armPosition.z + swing * armSpeed * Time.deltaTime, armMinZ, armMaxZ);
        craneArm.localPosition = armPosition;



        // Hold Shift to raise the grabber and Ctrl to lower it
        hookInput = 0f;

        if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
        {
            hookInput = 1f;
        }

        if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl))
        {
            hookInput = -1f;
        }

        // Move the grabber smoothly without detaching it from the crane
        if (hook != null)
        {
            Vector3 hookPosition = hook.localPosition;

            hookPosition.y = Mathf.Clamp(
                hookPosition.y + hookInput * hookSpeed * Time.deltaTime,
                hookMinHeight,
                hookMaxHeight
            );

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
