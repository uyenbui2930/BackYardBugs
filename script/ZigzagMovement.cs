using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZigzagMovement : MonoBehaviour
{
    public float dx = 0.001f; // Increment per frame for horizontal movement
    public float speedx = 5f; // Speed of horizontal movement
    public float amplitude = 2f; // Amplitude of the zigzag pattern
    public float frequency = 2f; // Frequency of the zigzag pattern
    public float horizontalLimit = 8.0f; // Limit for horizontal movement

    void Update()
    {
        // Get the current position
        Vector2 pos = transform.position;

        // Update horizontal position
        pos.x += dx * speedx;

        // Reset horizontal position if it exceeds the limit
        if (pos.x > horizontalLimit)
        {
            pos.x = -horizontalLimit;
        }

        // Update vertical position for zigzag motion using a sine wave
        pos.y = Mathf.Sin(Time.time * frequency) * amplitude;

        // Apply the new position
        transform.position = pos;
    }
}
