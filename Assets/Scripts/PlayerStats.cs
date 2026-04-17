using UnityEngine;
using System.Collections;
using System.Collections.Generic;


public class PlayerStats : MonoBehaviour
{
    public static bool canMove = true;  // Default value is true

    // Optional: Method to toggle movement
    public static void ToggleMovement(bool state)
    {
        canMove = state;
    }
} 