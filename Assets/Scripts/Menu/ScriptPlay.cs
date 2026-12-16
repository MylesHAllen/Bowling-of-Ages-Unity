using UnityEngine;
using UnityEngine.SceneManagement;

public class ScriptPlay : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Creates a function that only activates when called rathr than the game checking constantly
    public void PlayGame()
    {
        // Selects the next scene witch is scene game as that plays the main game
        SceneManager.LoadScene("SceneGame");
    }
}
