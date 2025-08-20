using System.Collections;
using System.Collections.Generic;
using UnityEngine;

 
public class TrapCard : MonoBehaviour
{
   

    public int trapPosition; // Trap position on the board
    public int trapCardID; // Unique ID for each trap card (to link to the image)

    public enum TrapType
    {
        ConditionalBackToStart,
        BackToStart,
        BackAndForth,
        AllMoveToStart, 
        AllOrNothing            
    }

    public TrapType trapType;

   public void ApplyTrapEffect(int playerIndex)
{
    FollowThePath playerPath = GameControl.GetPlayerPath(playerIndex);
    
    // Debug message
    Debug.Log($"Player {playerIndex + 1} landed on a trap: {trapType}");

    int diceRoll;

    // Handle each trap type separately
    switch (trapType)
    {
        case TrapType.ConditionalBackToStart:
            diceRoll = Random.Range(1, 7);
            Debug.Log($"Trap dice rolled: {diceRoll}");

            if (diceRoll % 2 == 0)
            {
                Debug.Log("Even roll: Nothing happens. Player stays on the trap.");
            }
            else
            {
                Debug.Log("Odd roll: Player is sent back to start.");
                MovePlayerToStart(playerIndex);
            }
            break;

        case TrapType.BackToStart:
            Debug.Log("Player is sent back to start.");
            MovePlayerToStart(playerIndex);
            break;

        case TrapType.BackAndForth:
            diceRoll = Random.Range(1, 7);
            Debug.Log($"Trap dice rolled: {diceRoll}");

            if (diceRoll % 2 == 0)
            {
                Debug.Log("Even roll: Player goes forward 2 spaces.");
                MovePlayerBySpaces(playerIndex, 1);
            }
            else
            {
                Debug.Log("Odd roll: Player goes backward 2 spaces.");
                MovePlayerBySpaces(playerIndex, -3);
            }
            break;

        case TrapType.AllMoveToStart:
            Debug.Log("All players are sent back to start.");
            for (int i = 0; i < 4; i++) // Loop through all players
            {
                MovePlayerToStart(i);
            }
            break;

        case TrapType.AllOrNothing:
            diceRoll = Random.Range(1, 7);
            Debug.Log($"Trap dice rolled: {diceRoll}");

            if (diceRoll % 2 == 0)
            {
                Debug.Log("Even roll: Foward 2 spaces");
                MovePlayerBySpaces(playerIndex, 1);
            }
            else
            {
                Debug.Log("Odd roll: Player is sent back to start.");
                MovePlayerToStart(playerIndex);
            }
            break;
            
    }
}

    private void MovePlayerToStart(int playerIndex)
{
    FollowThePath playerPath = GameControl.GetPlayerPath(playerIndex);
    playerPath.waypointIndex = 0;
    playerPath.transform.position = playerPath.waypoints[0].position; // Move immediately

    playerPath.moveAllowed = false;
    GameControl.UpdatePlayerStartWaypoint(playerIndex, 0);
}

    
    private void MovePlayerBySpaces(int playerIndex, int spaces)
{
    FollowThePath playerPath = GameControl.GetPlayerPath(playerIndex);
    int newPosition = Mathf.Clamp(playerPath.waypointIndex + spaces, 0, playerPath.waypoints.Length - 1);
    playerPath.waypointIndex = newPosition;
    playerPath.transform.position = playerPath.waypoints[newPosition].position; // Move immediately
    playerPath.moveAllowed = false;
    GameControl.UpdatePlayerStartWaypoint(playerIndex, newPosition);
}


    
}
