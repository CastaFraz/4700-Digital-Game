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
    public bool isSolved;

    public Button[] numBut = new Button[11];
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // "PuzzleManager" is the tag of the Puzzle Manager object in Main Scene
        // This has to be done when scene is loaded in
        pm = GameObject.FindWithTag("PuzzleManager");
        // Gets the script attached to object
        puzzlemanager = pm.GetComponent<PuzzleManager>();

        // Call function to clear the code
        if (puzzlemanager.PuzzleStatus[9] == 1) {
            isSolved = true;
        }
        else { isSolved = false; }

        if (isSolved) {
            SetSolved();
        }
        else {
            ClearCode();
        }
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

        for (int i = 0; i < 4; i++) {
            textNum[i].GetComponent<TextMeshProUGUI>().text = "__";
        }
    }

    public void SetSolved()
    {
        // Set code to automatically show
        for (int i = 0; i < 4; i++) {
            textNum[i].GetComponent<TextMeshProUGUI>().text = CorrectCode[i].ToString();
        }
        // Disable number buttons
        for (int i = 0; i < 11; i++) {
            numBut[i].interactable = false;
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
            //Debug.Log("Correct");
            SetSolved();
            FBcompleted();
        }
    }

    public void FBcompleted()
    {
        isSolved = true;
        puzzlemanager.BoxUnlockDone();
    }
}
