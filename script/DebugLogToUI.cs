using UnityEngine;
using TMPro;

public class DebugLogToUI : MonoBehaviour
{
    public TextMeshProUGUI debugText;  // Reference to the UI Text component
    private string logMessages = "";   // Store accumulated log messages
    public int maxLines = 10;          // Max number of lines to display
    private float logDisplayTime = 5f; // Time in seconds to display the log message
    private float logTimer = 0f;       // Timer for displaying the log message

    void OnEnable()
    {
        Application.logMessageReceived += HandleLog;  // Subscribe to Unity's log event
    }

    void OnDisable()
    {
        Application.logMessageReceived -= HandleLog;  // Unsubscribe
    }

    void Update()
    {
        // If the timer is running, decrement it
        if (logTimer > 0f)
        {
            logTimer -= Time.deltaTime;

            // If time is up, clear the log
            if (logTimer <= 0f)
            {
                ClearLog();
            }
        }
    }

    // Handle incoming log messages
    
    void HandleLog(string logString, string stackTrace, LogType type)
    {
        // Check if the log message is related to a trap landing (you can refine this based on specific log strings)
        if (logString.Contains("roll"))
        {
            // Append the new log message
            logMessages = logString + "\n";

            // Limit the number of lines displayed
            var lines = logMessages.Split('\n');
            if (lines.Length > maxLines)
            {
                logMessages = string.Join("\n", lines, lines.Length - maxLines, maxLines);
            }

            // Update the UI Text
            debugText.text = logMessages;

            // Start the timer to clear the log after a short period
            logTimer = logDisplayTime;
        }
    }

    // Method to display the log message
    private void DisplayLog(string message)
    {
        logMessages = message + "\n";  // Set the new log message

        // Limit the number of lines displayed
        var lines = logMessages.Split('\n');
        if (lines.Length > maxLines)
        {
            logMessages = string.Join("\n", lines, lines.Length - maxLines, maxLines);
        }

        // Update the UI Text
        debugText.text = logMessages;

        // Start the timer to clear the log after a short period
        logTimer = logDisplayTime;
    }

    // Method to clear the log text
    private void ClearLog()
    {
        logMessages = "";
        debugText.text = logMessages;
    }
}
