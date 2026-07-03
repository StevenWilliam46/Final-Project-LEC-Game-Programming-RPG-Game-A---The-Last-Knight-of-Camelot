using UnityEngine;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public int currentHealth; // Current health of the player
    public int maxHealth; // Maximum health of the player
    public TMP_Text healthText; // Reference to the TextMeshProUGUI component for displaying health

    private void Start()
    {
       healthText.text = "HP: " + currentHealth + "/" + maxHealth; // Initialize the health text with the current health value
    }

    public void changeHealth (int amount)
    {
        currentHealth += amount;
        healthText.text = "HP: " + currentHealth + "/" + maxHealth; // Update the health text display

        if (currentHealth <= 0)
        {
            gameObject.SetActive(false); // Deactivate the player GameObject when health reaches 0
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   
}
