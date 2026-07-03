using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f; // Speed of the player movement
    public int FacingDirection = 1; // Direction the player is facing (1 for right, -1 for left)
    public Rigidbody2D rb; // Reference to the Rigidbody2D component
    public Animator animator; // Reference to the Animator component
    public PlayerCombat playerCombat; // Reference to the PlayerCombat script
    
    private void Update()
    {
        if(Input.GetButtonDown("Slash"))
        {
            playerCombat.Attack(); // Call the Attack method in PlayerCombat script
        }
    }
       void FixedUpdate()
    {
        float horizontalInput = Input.GetAxis("Horizontal"); // Get horizontal input (A/D or Left/Right arrow keys)
        float verticalInput = Input.GetAxis("Vertical"); 

        if (horizontalInput > 0 && FacingDirection == -1) // If moving right and facing left
        {
            Flip(); // Flip the player to face right
        }
        else if (horizontalInput < 0 && FacingDirection == 1) // If moving left and facing right
        {
            Flip(); // Flip the player to face left
        }

        animator.SetFloat("Horizontal",Mathf.Abs(horizontalInput)); // Set the horizontal parameter in the Animator
        animator.SetFloat("Vertical", Mathf.Abs(verticalInput)); // Set the vertical parameter in the Animator

        rb.linearVelocity = new Vector2(horizontalInput * speed, verticalInput * speed);
    }

    void Flip()
    {
        FacingDirection *= -1; // Change the facing direction
        Vector3 scale = transform.localScale; // Get the current scale of the player
        scale.x *= -1; // Flip the x scale to mirror the player
        transform.localScale = scale; // Apply the new scale to the player
    }
}
