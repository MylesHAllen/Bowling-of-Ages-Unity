using TMPro;
using UnityEngine;

public class ScriptPin : MonoBehaviour
{
    public ScriptGameManager GameManager;
    private Rigidbody objRb;
    // Creates an audio file slot in unity
    public AudioClip PinFall;
    // Stores a reference for the audiosource
    private AudioSource FallingPin;
    float PinPosition;
    bool Fallen = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Registers physical movement
        objRb = GetComponent<Rigidbody>();
        // Obtains and stores the audio source inside a variable
        FallingPin = objRb.GetComponent<AudioSource>();
    }


    // Update is called once per frame
    void Update()
    {
        /* Vector3.Angle measure the two bracketed numbers which are transform.up (the real time y direction of the pin) &
       Vector3.up (The up cooridnate in the world which is a fixed coordinate) */
        PinPosition = Vector3.Angle(transform.forward, Vector3.up);

        // Adds points to score when pin is knocked over using function in game manager
        if (PinPosition >= 40f && Fallen == false) {
            GameManager.AddScore(10);
            // Plays the falling pin audio source
            FallingPin.PlayOneShot(PinFall);
            Fallen = true;
        }
    }
}
