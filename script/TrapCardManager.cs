using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TrapCardManager : MonoBehaviour
{
    // List of all trap cards on the board
    public List<TrapCard> trapCards;

    // Parent object containing all trap card images
    public GameObject trapCardImagesParent;

    // Dictionary to map TrapCards to their corresponding UI Images
    private Dictionary<int, Image> trapCardImages = new Dictionary<int, Image>();

    void Start()
{
    // Get all Image components from the TrapCardImages parent
    Image[] images = trapCardImagesParent.GetComponentsInChildren<Image>();

    // Ensure the number of trap cards matches the number of images
    if (trapCards.Count != images.Length)
    {
        Debug.LogError("Mismatch between number of TrapCards and UI Images!");
        return;
    }

    // Populate the dictionary with trapCardID as the key
    for (int i = 0; i < trapCards.Count; i++)
    {
        // Assuming you have trapCardID in each TrapCard and it's unique, use it as the key
        trapCardImages[trapCards[i].trapCardID] = images[i]; // Use trapCardID instead of the TrapCard itself
        images[i].gameObject.SetActive(false);    // Hide all images initially
    }
}

    // Check if a player lands on a trap and display the trap card
   public void CheckAndApplyTrap(int playerIndex)
{
    FollowThePath playerPath = GameControl.GetPlayerPath(playerIndex); // Get the current path of the player

    foreach (TrapCard trap in trapCards)
{
    // Check if the player's current position (waypointIndex) matches the trap's position
    if (playerPath.waypointIndex == trap.trapPosition)
    {
        Debug.Log($"Player {playerIndex + 1} triggered a trap at waypoint {trap.trapPosition}!");

        // Apply the trap effect
        trap.ApplyTrapEffect(playerIndex);

        // Show the trap card image using trapCardID as the key
        if (trapCardImages.TryGetValue(trap.trapCardID, out Image trapImage)) // Use trapCardID instead of the TrapCard object
        {
            StartCoroutine(DisplayTrapCard(trapImage)); // Display the trap image
        }
        break; // Exit the loop after the trap has been triggered for this player
    }
}
}


    // Coroutine to display the trap card image briefly
    private IEnumerator DisplayTrapCard(Image trapImage)
    {
        trapImage.gameObject.SetActive(true); // Show the image
        yield return new WaitForSeconds(5f); // Wait for 5 seconds
        trapImage.gameObject.SetActive(false); // Hide the image
    }
}