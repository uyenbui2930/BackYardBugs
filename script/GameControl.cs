using UnityEngine;
using UnityEngine.UI;

public class GameControl : MonoBehaviour
{
     public static GameControl Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject); // Ensure only one instance exists
        }
    }
    public GameObject[] GetPlayerArray()
{
    return players;
}
public int GetPlayerIndex(GameObject player)
{
    // Check if the player exists in the players array
    for (int i = 0; i < GameControl.Instance.GetPlayerArray().Length; i++)
    {
        if (GameControl.Instance.GetPlayerArray()[i] == player)
        {
            return i; // Return the index if the player matches
        }
    }
    return -1; // Return -1 if the player is not found
}

    
    private static GameObject whoWinsTextShadow, player1MoveText, player2MoveText, player3MoveText, player4MoveText;

    private static GameObject player1, player2, player3, player4;

    [SerializeField]
    private string[] playerLabels = { "Butterfly", "Bee", "Spider", "Ladybug" };
   
    public TrapCardManager trapCardManager; // Reference to TrapCardManager

    public TrapCard trapCard;  // Reference to the TrapCard script
    private static GameObject[] players;  // Array to hold player GameObjects
    

    public static int diceSideThrown = 0;
    public static int[] playerStartWaypoints = new int[4]; // Array for start waypoints
    public static bool gameOver = false;
    public static GameObject GetPlayer(int playerIndex)
{
    return players[playerIndex];
}
public static void UpdatePlayerStartWaypoint(int playerIndex, int newWaypoint)
    {
        playerStartWaypoints[playerIndex] = newWaypoint;
    }
public void CheckForTraps(int playerIndex)
    {
        if (trapCardManager != null)
    {
        
        trapCardManager.CheckAndApplyTrap(playerIndex);
    }
    }

    // Use this for initialization
    void Start()
    {
        whoWinsTextShadow = GameObject.Find("WhoWinsText");
        player1MoveText = GameObject.Find("Player1MoveText");
        player2MoveText = GameObject.Find("Player2MoveText");
        player3MoveText = GameObject.Find("Player3MoveText");
        player4MoveText = GameObject.Find("Player4MoveText");

        player1 = GameObject.Find("Player1");
        player2 = GameObject.Find("Player2");
        player3 = GameObject.Find("Player3");
        player4 = GameObject.Find("Player4");
        players = new GameObject[] { player1, player2, player3, player4 };

        // Initialize waypoints
        for (int i = 0; i < playerStartWaypoints.Length; i++)
        {
            playerStartWaypoints[i] = 0; // Start all players at waypoint 0
        }

        player1.GetComponent<FollowThePath>().moveAllowed = false;
        player2.GetComponent<FollowThePath>().moveAllowed = false;
        player3.GetComponent<FollowThePath>().moveAllowed = false;
        player4.GetComponent<FollowThePath>().moveAllowed = false;

        whoWinsTextShadow.gameObject.SetActive(false);
        player1MoveText.gameObject.SetActive(true);
        player2MoveText.gameObject.SetActive(false);
        player3MoveText.gameObject.SetActive(false);
        player4MoveText.gameObject.SetActive(false);
    }
    public static FollowThePath GetPlayerPath(int playerIndex)
    {
        return players[playerIndex].GetComponent<FollowThePath>();
    }


    // Update is called once per frame
    void Update()
    {
        // Check movement for each player
        CheckPlayerMovement(player1, player1MoveText, 0);
        CheckPlayerMovement(player2, player2MoveText, 1);
        CheckPlayerMovement(player3, player3MoveText, 2);
        CheckPlayerMovement(player4, player4MoveText, 3);
    }

   void CheckPlayerMovement(GameObject player, GameObject moveText, int playerIndex)
{
    FollowThePath playerPath = player.GetComponent<FollowThePath>();
    if (playerPath.waypointIndex > playerStartWaypoints[playerIndex] + diceSideThrown)
    {
        playerPath.moveAllowed = false;
        moveText.gameObject.SetActive(false);
        if (playerPath.waypointIndex >= playerPath.waypoints.Length)
        {
            DeclareWinner(playerIndex);
            return;
        }
        playerStartWaypoints[playerIndex] = playerPath.waypointIndex - 1;
        // Apply trap effects immediately
        CheckForTraps(playerIndex);
        // After applying traps, update the UI or any additional logic
        ActivateNextPlayerMoveText(playerIndex);
    }
}


    void ActivateNextPlayerMoveText(int currentPlayerIndex)
    {
        int nextPlayerIndex = (currentPlayerIndex + 1) % 4;
        switch (nextPlayerIndex)
        {
            case 0:
                player1MoveText.gameObject.SetActive(true);
                break;
            case 1:
                player2MoveText.gameObject.SetActive(true);
                break;
            case 2:
                player3MoveText.gameObject.SetActive(true);
                break;
            case 3:
                player4MoveText.gameObject.SetActive(true);
                break;
        }
    }

    public void DeclareWinner(int playerIndex)
    {
        // Get the label for the winning player
        string winnerLabel = playerLabels[playerIndex];

        // Update the win text with the label
        whoWinsTextShadow.gameObject.SetActive(true);
        whoWinsTextShadow.GetComponent<Text>().text = $"{winnerLabel} Wins!";

        // Set the game as over
        gameOver = true;

        
    }

    public static void MovePlayer(int playerToMove)
    {
        switch (playerToMove)
        {
            case 1:
                player1.GetComponent<FollowThePath>().moveAllowed = true;
                break;
            case 2:
                player2.GetComponent<FollowThePath>().moveAllowed = true;
                break;
            case 3:
                player3.GetComponent<FollowThePath>().moveAllowed = true;
                break;
            case 4:
                player4.GetComponent<FollowThePath>().moveAllowed = true;
                break;
        }
    }
}
