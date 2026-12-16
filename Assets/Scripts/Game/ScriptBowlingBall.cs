using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;

public class Play_BowlingBall : MonoBehaviour
{
    // Variables for ball luanching
    public float LaunchSpeed = 10f;
    public float LaunchHeight = 0.1f;
    public bool Pressed = false;
    private Rigidbody objRb;
    private bool MoveForward;
    public bool BallLaunched = false;
    private bool leftMovement;
    private bool RightMovement;

    // Movement variables after launch
    private float RotatedAngle = 1f;
    private float SteerForce = 4f;

    // Rolling Audio
    public AudioClip BallRoll;
    private AudioSource RollingBall;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        objRb = GetComponent<Rigidbody>();
        RollingBall = objRb.GetComponent<AudioSource>();
        RollingBall.clip = BallRoll;
    }

    // Update is called once per frame
    void Update()
    {
        // Detects inputs 
        MoveForward = Input.GetKey(KeyCode.W);
        leftMovement = Input.GetKey(KeyCode.A);
        RightMovement = Input.GetKey(KeyCode.D);
    }

    // Plays rolling audio while in contact with the ramp
    private void OnCollisionStay(Collision collided)
    {
        if (collided.gameObject.CompareTag("Ramp"))
        {
            if (RollingBall != null && !RollingBall.isPlaying)
            {
                RollingBall.Play();
            }
        }
        else if (RollingBall != null && RollingBall.isPlaying)
        {
            RollingBall.Stop();
        }
    }

    
void FixedUpdate()
    {
        // Clamps the roation angle
        RotatedAngle = Mathf.Clamp(RotatedAngle, -45, 45);

        // Clamps the height and speed of the balls launch
        LaunchSpeed = Mathf.Clamp(LaunchSpeed, 1f, 10f);
        LaunchHeight = Mathf.Clamp(LaunchHeight, 0.1f, 5f);

        // Ball Aiming during launch
        if (!BallLaunched)
        {
            // Performs the roation action based on A or D input
            if (leftMovement)
            {
                objRb.transform.localEulerAngles = new Vector3(0, RotatedAngle, 0);
                RotatedAngle = RotatedAngle - 1;
            }
            else if (RightMovement)
            {
                objRb.transform.localEulerAngles = new Vector3(0, RotatedAngle, 0);
                RotatedAngle = RotatedAngle + 1;
            }

            // A loop for calculating ball launch & rotation
            if (MoveForward)
            {
                // Determines power for the ball launch
                Pressed = true;
                LaunchSpeed = LaunchSpeed + 0.1f;
                LaunchHeight = LaunchHeight + 0.1f;
            }
        }

        // Ball aiming after launch, during rolling
        else
        {
            // Checks for A input
            if (leftMovement)
            {
                // Causes the SteerForce variable to a negative X vector
                objRb.AddForce(Vector3.left * SteerForce, ForceMode.Force);
            }

            // Chesk for D input
            else if (RightMovement)
            {
                // Causes the SteerForce variable to a Positive X vector
                objRb.AddForce(Vector3.right * SteerForce, ForceMode.Force);
            }
        }

        // Launches the ball at variable power when 'w' is no longer pressed
        if (!MoveForward && Pressed && !BallLaunched)
        {
            // Stores the rotation the player has decided before launch
            Quaternion AimRotation = Quaternion.Euler(0f, RotatedAngle, 0f);
            // Sets the forward direction of the ball to match the aiming
            Vector3 AimForward = AimRotation * Vector3.forward;

            // Turns the speed and height from the launch into one vector
            Vector3 LaunchMomentum = (AimForward * LaunchSpeed) + (Vector3.up * LaunchHeight);
            // Makes sure momentum is kept after ball is launched
            objRb.AddForce(LaunchMomentum, ForceMode.Impulse);

            // Bools to make sure launch can only happen once per ball
            BallLaunched = true;
            Pressed = false;
        }
    }

}
