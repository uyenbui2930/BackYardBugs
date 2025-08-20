using UnityEngine;

public class FollowThePath : MonoBehaviour 
{
    public Transform[] waypoints; // Array of waypoints for the path

    [SerializeField]
    private float moveSpeed = 1f; // Movement speed of the player

    [HideInInspector]
    public int waypointIndex = 0; // Current index of the waypoint

    public bool moveAllowed = false; // Flag to allow movement

    

    // Use this for initialization
    private void Start() 
    {
        // Set the initial position of the player to the first waypoint
        if (waypoints.Length > 0) 
        {
            transform.position = waypoints[waypointIndex].transform.position;
        }
    }
    
    // Update is called once per frame
    private void Update() 
    {
        // Call Move() if movement is allowed
        if (moveAllowed) 
        {
            Move();
        }
    }

    private void Move() 
    {
        // Check if there are waypoints left to move to
        if (waypointIndex < waypoints.Length) 
        {
            // Move towards the current waypoint
            transform.position = Vector2.MoveTowards(transform.position,
                waypoints[waypointIndex].transform.position,
                moveSpeed * Time.deltaTime);

            // Check if the player has reached the current waypoint
            if (Vector2.Distance(transform.position, waypoints[waypointIndex].transform.position) < 0.1f) 
            {
                waypointIndex += 1; // Move to the next waypoint
            }
            // Check if the player has reached the final waypoint
                if (waypointIndex >= waypoints.Length)
                {
                    // Call DeclareWinner from GameControl
                    GameControl.Instance.DeclareWinner(GameControl.Instance.GetPlayerIndex(gameObject));
                }
           
        }
        
    }
    public void MoveToWaypoint(int newWaypointIndex)
{
    waypointIndex = newWaypointIndex;
    if (waypointIndex < waypoints.Length)
    {
        transform.position = waypoints[waypointIndex].position; // Instantly update position
    }
}

}