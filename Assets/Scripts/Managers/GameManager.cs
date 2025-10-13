using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

/// <summary>
/// Manages game state, level completion, and game over functionality.
/// Handles UI updates, scene transitions, and game restart logic.
/// </summary>
/// <remarks>
/// This script serves as the central game manager, coordinating between
/// different game systems and managing the overall game flow.
/// </remarks>
public class GameManager : MonoBehaviour
{
    [Header("Game State")]
    [Tooltip("Flag to prevent multiple game over triggers")]
    private bool gameHasEnded = false;
    
    [Header("UI Elements")]
    [Tooltip("UI panel shown when level is completed")]
    public GameObject completeLevelUI;
    
    [Tooltip("Text component for game over message")]
    public Text gameOverText;
    
    [Header("Game Over Settings")]
    [Tooltip("Delay before restarting the game after game over")]
    public float restartDelay = 0.7f;

    /// <summary>
    /// Called when the player completes a level.
    /// Shows the level completion UI and logs the achievement.
    /// </summary>
    public void CompleteLevel()
    {
        Debug.Log("Level Won");
        completeLevelUI.SetActive(true);
    }

    /// <summary>
    /// Called when the game should end (player collision or fall).
    /// Prevents multiple triggers and starts the restart sequence.
    /// </summary>
    public void EndGame()
    {
        // Prevent multiple game over triggers
        if (gameHasEnded)
            return;
        
        // Update UI with game over message
        if (gameOverText != null)
            gameOverText.text = "Game Over";
        
        Debug.Log("Game Over");
        gameHasEnded = true;
        
        // Start restart sequence with delay
        StartCoroutine(RestartAfterDelay());
    }

    /// <summary>
    /// Coroutine that waits for a delay before restarting the game.
    /// Clears the game over text and restarts the current scene.
    /// </summary>
    /// <returns>IEnumerator for coroutine execution</returns>
    IEnumerator RestartAfterDelay()
    {
        yield return new WaitForSeconds(restartDelay);
        
        // Clear game over text
        if (gameOverText != null)
            gameOverText.text = "";
        
        // Restart the current scene
        Restart();
    }

    /// <summary>
    /// Restarts the current scene by reloading it.
    /// This resets all game objects to their initial state.
    /// </summary>
    void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}