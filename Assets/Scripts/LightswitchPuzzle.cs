using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using System;

public class LightswitchPuzzle : MonoBehaviour
{

    // Gameobject for the Puzzle Manager OBJECT in Main Scene
    // CAN NOT be set in Inspector / Editor
    GameObject pm;
    // Variable for specific puzzlemanager script
    public PuzzleManager puzzlemanager;

    int Rows = 4; 
    int Columns = 4;
    public int[,] Grid = new int[4, 4];

    int colrs = 3;
    public Color[] colours = new Color[] {Color.white, Color.red, Color.yellow, Color.blue, Color.orange, Color.green, Color.purple, Color.black};

    public bool isSolved;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // "PuzzleManager" is the tag of the Puzzle Manager object in Main Scene
        // This has to be done when scene is loaded in
        pm = GameObject.FindWithTag("PuzzleManager");
        // Gets the script attached to object
        puzzlemanager = pm.GetComponent<PuzzleManager>();

        if (puzzlemanager.PuzzleStatus[7] == 1) {
            isSolved = true;
        }
        else { isSolved = false; }

        if (isSolved) {
            SetSolved();
        }
        else {
            SetClear();
            Debug.Log("Set Clear");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // For if we want to add a reset button
    public void SetClear() 
    {
        for (int i = 0; i < Rows; i++)
        {
            for (int j = 0; j < Columns; j++)
            {
                Grid[i, j] = 0;
                //Debug.Log(i.ToString() + j.ToString());
            }
        }
    }

    public void SetSolved()
    {
        //[0,1] -> red (1)
        //[0,3] -> orange (4)
        //[2,3] -> green (5)

        // Row 0: red (Grid[0, j])
        // Row 2: blue Grid[2, j]
        // Column 3: yellow (Grid[i, 3])

        for (int j = 0; j < Columns; j++)
        {
            string square = "0," + j.ToString();
            GameObject cell = GameObject.Find(square);
            cell.GetComponent<Image>().color = colours[1];
        }

        for (int j = 0; j < Columns; j++)
        {
            string square = "2," + j.ToString();
            GameObject cell = GameObject.Find(square);
            cell.GetComponent<Image>().color = colours[2];
        }

        for (int i = 0; i < Rows; i++)
        {
            string square = i.ToString() + ",3";
            GameObject cell = GameObject.Find(square);
            cell.GetComponent<Image>().color = colours[3];
        }

        GameObject.Find("0,3").GetComponent<Image>().color = colours[4];
        GameObject.Find("2,3").GetComponent<Image>().color = colours[5];
    }

    public void RowColorSwitch(int buttonNum)
    {

        // row index 0 will ALWAYS be the color its at
        int prev = Grid[buttonNum, 0];
        int cur;
        if (prev == colrs)
        {
            // set color back to 0
            cur = 0;
        }
        else { cur = prev + 1; }

        // Set colors to the cells

        for (int j = 0; j < Columns; j++)
        {
            string square = buttonNum.ToString() + "," + j.ToString();
            GameObject cell = GameObject.Find(square);

            // checks the column that j is (column j row 3)
            int clmColr = Grid[3, j];
            bool isOrange = (clmColr, cur) is (1, 2) or (2, 1);
            bool isGreen = (clmColr, cur) is (2, 3) or (3, 2);
            bool isPurple = (clmColr, cur) is (3, 1) or (1, 3);
            int hitCol;
            //Debug.Log("J row 3: " + clmColr.ToString());

            if (clmColr != 0)
            {
                if (clmColr == cur) {
                    //Debug.Log("Same color");
                }
                else {
                    if (isOrange) {
                        hitCol = 4;
                    }
                    else if (isGreen) {
                        hitCol = 5;
                    }
                    else if (isPurple) {
                        hitCol = 6;
                    }
                    else if (cur == 0) {
                        hitCol = clmColr;
                    }
                    else {
                        hitCol = 7;
                    }
                    Grid[buttonNum, j] = hitCol;
                    cell.GetComponent<Image>().color = colours[hitCol];
                }
            }
            else {
                Grid[buttonNum, j] = cur;
                cell.GetComponent<Image>().color = colours[cur];
            }
        }
        CheckPuzzle();
    }

    public void ColumnColorSwitch(int buttonNum)
    {
        // column index 3 will ALWAYS be the color its at
        int prev = Grid[3, buttonNum];
        int cur;
        if (prev == colrs)
        {
            // set color back to 0
            cur = 0;
        }
        else { cur = prev + 1; }

        for (int i = 0; i < Rows; i++)
        {
            string square = i.ToString() + "," + buttonNum.ToString();
            GameObject cell = GameObject.Find(square);
            // Update color of rows
            // check row to see the color its hitting
        
            int rowCol = Grid[i, 0];
            bool isOrange = (rowCol, cur) is (1, 2) or (2, 1);
            bool isGreen = (rowCol, cur) is (2, 3) or (3, 2);
            bool isPurple = (rowCol, cur) is (3, 1) or (1, 3);
            int hitCol;
            //Debug.Log("row color: " + rowCol.ToString());

            if (rowCol != 0) 
            {
                if (rowCol == cur) {
                    //Debug.Log("Same color");
                }
                else {
                    if (isOrange) {
                        hitCol = 4;
                    }
                    else if (isGreen) {
                        hitCol = 5;
                    }
                    else if (isPurple) {
                        hitCol = 6;
                    }
                    else if (cur == 0) {
                        hitCol = rowCol;
                    }
                    else {
                        hitCol = 7;
                    }
                Grid[i, buttonNum] = hitCol;
                cell.GetComponent<Image>().color = colours[hitCol];
                }
            }
            else {
                Grid[i, buttonNum] = cur;
                cell.GetComponent<Image>().color = colours[cur];
            }
        }
        CheckPuzzle();
    }

    public void CheckPuzzle() 
    {
        //[0,1] -> red (1)
        //[0,3] -> orange (4)
        //[2,3] -> green (5)

        if (Grid[0,1] == 1 && Grid[0,3] == 4 && Grid[2,3] == 5)
        {
            Debug.Log("Solved");
            isSolved = true;
            puzzlemanager.LightswitchDone();
        }
    }
}
