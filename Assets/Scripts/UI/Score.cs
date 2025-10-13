using UnityEngine;
using TMPro;

/// <summary>
/// Manages the scoring system for the endless runner game.
/// Updates the score display based on the player's forward progress.
/// </summary>
/// <remarks>
/// The score is calculated based on the player's Z position (forward movement).
/// This provides a simple but effective scoring mechanism for the endless runner.
/// </remarks>
public class Score : MonoBehaviour
{
    [Header("Score Settings")]
    [Tooltip("Reference to the player's transform for position tracking")]
    public Transform player;
    
    [Tooltip("TextMeshPro UI component for displaying the score")]
    public TextMeshProUGUI scoreText;
    
    [Header("Score Display")]
    [Tooltip("Format string for displaying the score (0 = no decimal places)")]
    public string scoreFormat = "0";

    /// <summary>
    /// Called every frame to update the score display.
    /// Calculates score based on player's forward position (Z-axis).
    /// </summary>
    void Update()
    {
        // Update score text with player's Z position (forward progress)
        scoreText.text = player.position.z.ToString(scoreFormat);
    }
}
