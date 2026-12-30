using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using System;

public class TypewriterPuzzle : MonoBehaviour
{

    // Gameobject for the Puzzle Manager OBJECT in Main Scene
    // CAN NOT be set in Inspector / Editor
    GameObject pm;
    // Variable for specific puzzlemanager script
    public PuzzleManager puzzlemanager;

    public string correctString;

    private GameObject target;

    string typedString;

    // Typed characters go into an array of chars...
    public char[] typedChar = new char[6];
    //public char[] correctChar = new char[6];
    int index;

    public GameObject paperVisual;

    bool isSolved;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        // "PuzzleManager" is the tag of the Puzzle Manager object in Main Scene
        // This has to be done when scene is loaded in
        pm = GameObject.FindWithTag("PuzzleManager");
        // Gets the script attached to object
        puzzlemanager = pm.GetComponent<PuzzleManager>();

        if (puzzlemanager.catVisible) {
            isSolved = true;
        }
        else { isSolved = false; }

        if (isSolved) {
            setSolved();
        }
        else {
            setClear();
        }
    }

    public void setSolved() 
    {
        paperVisual.SetActive(true);
    }

    public void setClear()
    {
        typedString = "";
        correctString = "book";

        index = 0;
        paperVisual.SetActive(false);
    }

    void OnEnable()
    {
        if (Keyboard.current != null) {
            Keyboard.current.onTextInput += OnTextInput;
        }
    }

    void OnDisable()
    {
        if (Keyboard.current != null) {
            Keyboard.current.onTextInput -= OnTextInput;
        }
    }

    void OnTextInput(char character)
    {
        if (character == '\b')
        {
            if (index > 0) {
                Debug.Log("Delete");

                target = GameObject.Find(typedChar[index-1].ToString());
                if (target != null) {
                    //Debug.Log("Button: " + target.name);
                    target.GetComponent<Image>().color = Color.white;
                }   

                typedChar[index-1] = ' ';
                index = index - 1;
                
                for (int i = 0; i < index; i++) {
                    Debug.Log("now:" + typedChar[i]);
                }
            }
        }
        else if (character == '\n' || character == '\r')
        {
            //Debug.Log("Submitted: " + typedString);
            //string s = new string(typedChar);
            string s = "";

            Debug.Log("Submitted: " + s);
            for (int i = 0; i < index; i++) {
                Debug.Log("Char:" + typedChar[i]);
                s = s + typedChar[i];
            }
            CheckString(s);
        }
        else if (index >= 6)
        {
            //Debug.Log("Submitted: " + typedString);
            string s = "";

            Debug.Log("Submitted: " + s);
            for (int i = 0; i < index; i++) {
                Debug.Log("Char:" + typedChar[i]);
                s = s + typedChar[i];
            }
            CheckString(s);
        }
        else {
            //typedString += character;

            typedChar[index] = character;

            Debug.Log("Key: " + character);

            target = GameObject.Find(character.ToString());
            if (target != null) {
                //Debug.Log("Button: " + target.name);
                target.GetComponent<Image>().color = Color.red;
            }
            index += 1;
        }
    }

    public void CheckString(string s)
    {
        
        if (string.Equals(s, correctString, StringComparison.OrdinalIgnoreCase))
        {
            Debug.Log("Correct");
            isSolved = true;
            paperVisual.SetActive(true);

            //Call to set up book to be clicked in puzzle manager
            puzzlemanager.TypewriterKeyIn();
        }
        else {

            typedString = "";
            // clear array of chars
            for (int i = 0; i < index; i++) 
            {
                //Debug.Log(typedChar[i]);
                target = GameObject.Find(typedChar[i].ToString());
                if (target != null) {
                    target.GetComponent<Image>().color = Color.white;
                }
                typedChar[i] = ' ';
            }
            index = 0;
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    
}
