using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using System;
using System.Linq;

public class FinalBoxPuzzle : MonoBehaviour
{
    // Gameobject for the Puzzle Manager OBJECT in Main Scene
    // CAN NOT be set in Inspector / Editor
    GameObject pm;
    // Variable for specific puzzlemanager script
    public PuzzleManager puzzlemanager;
    
    // Code: The array of ints that gets inputted by player
    public int[] code = new int[4];
    // CorrectCode: The array of ints that is the correct number - SET IN EDITOR
    public int[] CorrectCode = new int[4];

    // Array of GameObjects that is for the number display on the box (Text mesh)
    public GameObject[] textNum = new GameObject[4];

    // Index of the digits in the code
    int index;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Call function to clear the code
        ClearCode();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // Function that resets the code back to start
    public void ClearCode() 
    {
        index = 0;

        for(int i = 0; i < 4; i++) {
            code[i] = 0;
        }

        foreach(GameObject text in textNum) {
            text.GetComponent<TextMeshProUGUI>().text = "_";
        }

    }

    // Called when numberpad button is pressed
    public void NumpadPress(int b)
    {

        if (index > 3) {
            Debug.Log("No more digits");
        }
        else {
            code[index] = b;
            Debug.Log(code[index].ToString());

            textNum[index].GetComponent<TextMeshProUGUI>().text = b.ToString();

            if (index == 3) {
                checkCode();
            }

            index = index + 1;
        }
    }

    public void checkCode()
    {
        if (code.SequenceEqual(CorrectCode)) {
            Debug.Log("Correct");
            //FBcompleted();
        }
    }

    public void FBcompleted()
    {
        puzzlemanager.BoxUnlockDone();
    }
}
