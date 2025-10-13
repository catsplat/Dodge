using UnityEngine;

/// <summary>
/// Handles player movement and input for the 3D endless runner game.
/// Manages automatic forward movement and side-to-side dodging controls.
/// </summary>
/// <remarks>
/// This script implements physics-based movement using Unity's Rigidbody system.
/// The player moves forward automatically and can dodge left/right using A/D keys.
/// </remarks>
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("Rigidbody component for physics-based movement")]
    public Rigidbody rb;
    
    [Tooltip("Force applied forward to move the player automatically")]
    public float forwardForce = 2000f;
    
    [Tooltip("Force applied sideways when dodging left or right")]
    public float sideForce = 500f;

    [Header("Game Over Detection")]
    [Tooltip("Y position threshold for game over (falling off the map)")]
    public float fallThreshold = -1f;

    /// <summary>
    /// Called every fixed frame to handle physics-based movement.
    /// Uses FixedUpdate for consistent physics calculations.
    /// </summary>
    void FixedUpdate()
    {
        // Apply constant forward force for automatic movement
        rb.AddForce(0, 0, forwardForce * Time.deltaTime);

        // Handle right movement (D key)
        if (Input.GetKey("d"))
        {
            rb.AddForce(sideForce * Time.deltaTime, 0, 0, ForceMode.VelocityChange);
        }
        
        // Handle left movement (A key)
        if (Input.GetKey("a"))
        {
            rb.AddForce(-sideForce * Time.deltaTime, 0, 0, ForceMode.VelocityChange);
        }
        
        // Check for game over condition (falling off the map)
        if (rb.position.y < fallThreshold)
        {
            FindFirstObjectByType<GameManager>().EndGame();
        }
    }
}