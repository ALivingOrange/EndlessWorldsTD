
/***************************************************************
* file: GameOverTester.cs
* author: Dylan Diaz
* class: CS 4700 - Game Development
* assignment: Endless Worlds TD
* date last modified: 11/29/2026
*
* purpose: Temporarily tests the Game Over system without
*          requiring actual gameplay defeat.
****************************************************************/

using UnityEngine;
using UnityEngine.InputSystem;

public class GameOverTester : MonoBehaviour
{
    // function: Update
    // purpose: Press G to trigger Game Over during testing.
    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.gKey.wasPressedThisFrame)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.EndGame();
            }
        }
    }
}