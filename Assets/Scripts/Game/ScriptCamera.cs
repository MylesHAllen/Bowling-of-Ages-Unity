using UnityEngine;

public class ScriptCamera : MonoBehaviour
{
    public Transform Ball;
    public Vector3 CameraDistance = new Vector3 (0f, 2f, -2f);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // Lets updates happen before this one runs so the camera follows the ball smoothly 
    private void LateUpdate()
    {
        // Checks if the ball exists in the scene
        if (Ball == null) return;

        // Sets cameras position based on balls position
        transform.position = Ball.position + CameraDistance;
        // Faces the direction of the ball
        transform.LookAt(Ball.position);
    }
}
