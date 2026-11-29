using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class PuzzleManager : MonoBehaviour
{
    // Script that handles Room changes & Puzzle triggers
    // This includes puzzle outcomes

    // ORDER OF PUZZLES
    // 0: Ghost Awaken Button (P)
    // 1: Bookmark (D)
    // 2: Picture Rearrange (P)
    // 3: Clock (D)
    // 4: Bird Map (P)
    // 5: Typewriter (D)
    // 6: Mirror (P)
    // 7: Light Switch (D)
    // 8: Shadow (P)
    // 9: Box Unlocking (D)

// -- PUZZLE TRACKING ------------------------------------------
    
    // ARRAY OF PUZZLE COMPLETION STATUS
    // 0 = Not completed, 1 = completed
    public int[] PuzzleStatus = new int[10];
    // INDEX TO TRACK PUZZLE 
    public int PuzzleIndex;

// -- ROOM CHANGING VARIABLES ----------------------------------

    // GHOST BUTTON SCENE STRING - SET IN EDITOR
    // Scene called here and not Items because of the lack of exit button + first puzzle in order
    public string GBscene;

    // VISUAL OF DIGITAL STORY CLUE - SET IN EDITOR
    public GameObject storyItem;

    // ARRAY OF PICTURES IN PICTURE-REARRANGE PUZZLE - SET IN EDITOR
    public GameObject[] pictures = new GameObject[4];

    // ARRAY OF SPRITE (ASSETS) - SET IN EDITOR
    // NoUV is normal pictures when UV is off
    public Sprite[] picNoUV = new Sprite[4];
    // UV is pictures under the UV light
    public Sprite[] picUV = new Sprite[4];

    // BOOLEAN OF IF UV LIGHT IS ON OR OFF
    public bool isState2;
    // VISUAL OVERLAY OF THE UV LIGHT - SET IN EDITOR
    // This is just a sprite object that's on layer 7 (above clickable objects) & Ignore Raycast (so can be clicked through)
    public GameObject UVvisual;

    // VISUAL OF DIGITAL BIRD CLUE - SET IN EDITOR
    // Appears after clock completed
    public GameObject birdItem;

    // This gets called when main scene is loaded (WONT get recalled when scene added in)
    void Start()
    {
        // Set all puzzles as incomplete (value 0)
        for (int i = 0; i < 10; i++) {
            PuzzleStatus[i] = 0;
        }
        PuzzleIndex = 0;

        // Load in Ghost Button Scene
        // Done in Start to force player to do it FIRST
        // Called in PuzzleManager (instead of Items) due to lack of item press to trigger it
        SceneManager.LoadScene(GBscene, LoadSceneMode.Additive);

        // Disable Story clue
        // Might need to put in an if / else statement if scene is exited
        storyItem.SetActive(false);

        // Disable UV light boolean & visual
        isState2 = false;
        UVvisual.SetActive(false);

        // Set all pictures to default sprite (No UV sprite)
        for (int i = 0; i < 4; i++) {
               pictures[i].GetComponent<SpriteRenderer>().sprite = picNoUV[i];
            }

        // Disable Bird clue
        if (PuzzleStatus[3] == 1) {
            birdItem.SetActive(true);
        }
        else { 
            birdItem.SetActive(false);
        }

        Debug.Log("Main Scene Start");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // IGNORE THIS FUNCTION FOR NOW
    // Function might be removed later
    public void PuzzleCompleted(int PuzzleNum) 
    {
        // if (PuzzleIndex < 10) {
        //     PuzzleStatus[PuzzleIndex] = 1;

        //     PuzzleIndex = PuzzleIndex + 1;
        // }
        
        // switch(PuzzleNum)
        // {
        //     case 1: // Ghost Button Awaken
        //         GhostAwaken();
        //         break;
        //     case 2:
        //         BookmarkDone();
        //         break;
        //     case 3:
        //         // isState2 = true
        //             // have isState2 set to false when UV lights turn off
        //         PictureArrange();
        //         break;
        //     case 4:
        //         ClockDone();
        //         break;
        //     case 5:
        //         BirdMap();
        //         break;
        // }
    }

// -- THESE FUNCTIONS ARE CALLED WHEN PUZZLE IS FINISHED -------
    
    // Called by Physical tech
    // Temporarly called by button on Ghost Button Scene 
    public void GhostAwaken()
    {
        PuzzleStatus[0] = 1;
        
        // Unload scene to show room 
        SceneManager.UnloadSceneAsync (GBscene);
    }

    // Called from BookmarkPuzzle.cs
    public void BookmarkDone()
    {
        Debug.Log("Bookmark Done");
        PuzzleStatus[1] = 1;

        // Digital story clue visible
        storyItem.SetActive(true);

        // Physical call to show the paper (OUTCOME)
    }

    // Called from Physical tech
    // Temporarly called from circle button above pictures
    public void PictureArrange()
    {
        PuzzleStatus[2] = 1;

        Debug.Log("Button Hit");

        // isState2 toggled in other function, this is just here for testing / prototype
        // !isState2 changed to true when physical tech hooked up 
        isState2 = !isState2;

        // if UV light is on
        if (isState2) {
            Debug.Log("State2");
            
            // Enable the UV visual
            UVvisual.SetActive(true);
            // Set the sprite image to the associated UV sprite
            for (int i = 0; i < 4; i++) {
                pictures[i].GetComponent<SpriteRenderer>().sprite = picUV[i];
            }

        }
        // If UV light is off (WILL BE COMMENTED OUT WHEN PUZZLE THAT TURNS OFF UV IS SET UP)
        else {
            Debug.Log("State1");
            UVvisual.SetActive(false);
            for (int i = 0; i < 4; i++) {
                pictures[i].GetComponent<SpriteRenderer>().sprite = picNoUV[i];
            }
        }
    }

    // Called from ClockPuzzleText.cs
    public void ClockDone() 
    {
        Debug.Log("Clock Done");
        PuzzleStatus[3] = 1;

        // Bird clue visible
        birdItem.SetActive(true);
        // Call for bird audio here as well when set up

        // Physical clock time update + Bird call
    }

    // Called from Physical tech
    public void BirdMap()
    {
        Debug.Log("BirdMap Done");
        PuzzleStatus[4] = 1;
        //
    }
}
