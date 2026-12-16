using UnityEngine;

public class ScriptEnemy : MonoBehaviour
{
    public ScriptGameManager GameManager;
    public AudioClip SoundClip;
    private bool hit = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Runs when a collision happens and stores the collision in the collided variable
    private void OnCollisionEnter(Collision collided)
    {
        // Checks if BowlingBall collided with the enemy
        if (collided.gameObject.CompareTag("BowlingBall") && hit == false)
        {
            // Subtracts 10 from total score
            hit = true;
            GameManager.SubtractScore(10);
            // Plays the audio on a temporary object that exists even when the object is destroyed to play the full sound
            AudioSource.PlayClipAtPoint(SoundClip, transform.position);
            Destroy(gameObject);
            
        }
    }
}
