
/***************************************************************
*file: WorldGenerationRunner.cs
*author: Andrew Fincher
*class: CS 4700 - Game Development
*assignment: Program 3
*date last modified: 11/29/2026
*
*purpose: This program triggers world generation when the
*         test scene starts.
****************************************************************/

using UnityEngine;

public class WorldGenerationRunner : MonoBehaviour
{
    // Instance variables
    [SerializeField] private WorldGeneration worldGeneration;

    //function: runWorldGeneration
    //purpose: Calls the world generation function and checks
    //         whether the world was successfully generated.
    private void runWorldGeneration()
    {
        if (worldGeneration == null)
        {
            Debug.LogError("WorldGeneration reference is missing!");
            return;
        }

        bool success = worldGeneration.GenerateWorld();

        if (!success)
        {
            Debug.LogError("World generation failed!");
        }
    }

    //function: Start
    //purpose: Starts world generation when the scene begins.
    private void Start()
    {
        runWorldGeneration();
    }
}
