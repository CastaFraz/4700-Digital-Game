using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class LightSwitch : MonoBehaviour
{
    public PuzzleManager puzzleManager;

    public void ActivateSwitch()
    {
        Debug.Log("Light Switch activated");
        puzzleManager.PuzzleCompleted(8);
    }
}
