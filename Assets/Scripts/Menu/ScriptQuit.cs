using UnityEngine;

public class ScriptQuit : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Creates a function that is called upon to quit the game
    public void QuitGame()
    {
        // Quits the game
        Application.Quit();

        // Lets me test in unity as it checks if the game is running in unity to execute this code
    #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
    #endif
    }
}
