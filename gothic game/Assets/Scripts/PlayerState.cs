using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum PlayerState
{
    Inactive, // Not participating in the current game
    Active,   // Participating in the game
    Won,      // Finished and won
    Lost      // Finished and lost
}
