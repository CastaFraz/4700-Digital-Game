using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Unity coordinates digital puzzle transitions. The Arduinos independently
// validate the Ghost code and all four RFID reader slots.
public class PuzzleManager : MonoBehaviour
{
    // 0 Ghost, 1 Bookmark, 2 RFID Pictures, 3 Digital Clock,
    // 4 Bird (skipped), 5 Typewriter, 6 Mirror (skipped),
    // 7 Light Switch, 8 Shadow, 9 Box Unlocking.
    public int[] PuzzleStatus = new int[10];
    public int PuzzleIndex;

    [Header("Existing scenes and clue objects")]
    public string GBscene;
    public GameObject storyItem; // Picture re-arrange story
    public GameObject birdItem; //The goose
    public GameObject catItem; // Ascii art of cat (Typewriter)
    public GameObject catBook; // Book with cat that has key
    public Sprite[] catbookSprite = new Sprite[2];
    public GameObject birdMapOutcome;
    public GameObject drawerOutcome;

    [Header("Picture-rearrange and UV visuals")]
    public GameObject[] pictures = new GameObject[4];
    public Sprite[] picNoUV = new Sprite[4];
    public Sprite[] picUV = new Sprite[4];
    public bool isState2;
    public GameObject UVvisual;

    [Header("SwitchBox Open variables")]
    public GameObject lightSwitchButton;
    public bool SwitchOpen;
    public Sprite LSopen;
    public Sprite LSclose;

    [Header("General Room Light visuals")]
    public GameObject DimLightVisual;
    public GameObject WhiteLightVisual;
    public GameObject finalBoxButton;
    Button boxButton;
    public bool FboxActive;
    public Sprite FBdark;
    public Sprite FBlight;

    [Header("Serial communications")]
    public ArduinoSerialHub hub;

    [Header("Physical clock")]
    [Tooltip("Only enable if the physical clock hands were actually set to 12:00 before starting Unity.")]
    public bool initializeClockAtTwelve = true;
    [Range(1, 12)] public int solvedClockHour = 3;
    [Range(0, 59)] public int solvedClockMinute = 30;

    private bool uvOn;
    private bool whiteOn;
    private bool clockHomeRequested;
    private bool clockHomed;
    private bool clockTargetPending;
    private int clockTargetHour;
    private int clockTargetMinute;
    public bool catVisible;

    private void OnEnable()
    {
        if (hub != null) hub.LineReceived += OnArduinoLine;
    }

    private void OnDisable()
    {
        if (hub != null) hub.LineReceived -= OnArduinoLine;
    }

    private void Start()
    {
        if (PuzzleStatus == null || PuzzleStatus.Length != 10)
            PuzzleStatus = new int[10];
        Array.Clear(PuzzleStatus, 0, PuzzleStatus.Length);
        PuzzleIndex = 0;
        uvOn = false;
        whiteOn = false;
        clockHomeRequested = false;
        clockHomed = false;
        clockTargetPending = false;
        catVisible = false;
        FboxActive = false;
        SwitchOpen = false;

        if (DimLightVisual != null) DimLightVisual.SetActive(false);
        if (WhiteLightVisual != null) WhiteLightVisual.SetActive(false);
        boxButton = finalBoxButton.GetComponent<Button>();
        boxButton.interactable = FboxActive;
        finalBoxButton.GetComponent<SpriteRenderer>().sprite = FBdark;

        if (storyItem != null) storyItem.SetActive(false);
        if (birdItem != null) birdItem.SetActive(false);
        if (birdMapOutcome != null) birdMapOutcome.SetActive(false);
        if (catItem != null) catItem.SetActive(false);
        catBook.GetComponent<SpriteRenderer>().sprite = catbookSprite[0];
        catBook.GetComponent<Button>().interactable = catVisible;
        if (drawerOutcome != null) drawerOutcome.SetActive(false);
        SetPictureUVState(false);

        lightSwitchButton.GetComponent<Button>().interactable = SwitchOpen;
        lightSwitchButton.GetComponent<SpriteRenderer>().sprite = LSclose;

        if (!string.IsNullOrEmpty(GBscene) && !SceneManager.GetSceneByName(GBscene).isLoaded)
            SceneManager.LoadScene(GBscene, LoadSceneMode.Additive);

        if (hub == null)
            Debug.LogError("[PuzzleManager] Assign ArduinoSerialHub in the Inspector.");
        else
            StartCoroutine(InitializeBoards());
    }

    // PHYSICAL TECH FUNCTIONS --------------------------------------------------

    private IEnumerator InitializeBoards()
    {
        // Opening a Nano USB serial port can reset the board.
        yield return new WaitForSecondsRealtime(2f);
        Send(ArduinoSerialHub.Device.RFID, "GET");
        Send(ArduinoSerialHub.Device.Effects, "GET");
        SyncBoards();
        if (initializeClockAtTwelve && !clockHomeRequested)
            CalibratePhysicalClock(12, 0, 0);
    }

    private void Send(ArduinoSerialHub.Device device, string command)
    {
        if (hub != null) hub.Send(device, command);
    }

    private void SyncBoards()
    {
        Send(ArduinoSerialHub.Device.Effects,
             "ARM,GHOST," + (PuzzleStatus[0] == 0 ? "1" : "0"));
        Send(ArduinoSerialHub.Device.RFID,
             "ARM," + (PuzzleStatus[1] == 1 && PuzzleStatus[2] == 0 ? "1" : "0"));
        Send(ArduinoSerialHub.Device.Effects, "LED,UV," + (uvOn ? "1" : "0"));
        Send(ArduinoSerialHub.Device.Effects, "LED,SHADOW," + (whiteOn ? "1" : "0"));
    }

    private void OnArduinoLine(ArduinoSerialHub.Device device, string line)
    {
        if (line.StartsWith("CONNECTION_ERROR,"))
        {
            Debug.LogError("[Arduino] " + line);
            return;
        }

        if (line.StartsWith("IDENT,"))
        {
            if (device == ArduinoSerialHub.Device.RFID)
                Send(device, "ARM," +
                     (PuzzleStatus[1] == 1 && PuzzleStatus[2] == 0 ? "1" : "0"));
            else
            {
                Send(device, "ARM,GHOST," + (PuzzleStatus[0] == 0 ? "1" : "0"));
                Send(device, "LED,UV," + (uvOn ? "1" : "0"));
                Send(device, "LED,SHADOW," + (whiteOn ? "1" : "0"));
                if (initializeClockAtTwelve && !clockHomeRequested)
                    CalibratePhysicalClock(12, 0, 0);
            }
            return;
        }

        if (device == ArduinoSerialHub.Device.RFID)
        {
            if (line == "RFID,COMPLETE" && PuzzleStatus[1] == 1 && PuzzleStatus[2] == 0)
                PictureArrange();
            return;
        }

        if (line == "GHOST,COMPLETE" && PuzzleStatus[0] == 0)
        {
            GhostAwaken();
        }
        else if (line == "CLOCK,HOMED")
        {
            clockHomed = true;
            if (clockTargetPending) SendClockTarget();
        }
        else if (line == "CLOCK,HOME_REQUIRED")
        {
            clockHomed = false;
            Debug.LogWarning("[Clock] Physical clock must be aligned and homed.");
        }
        else if (line == "CLOCK,AT_TARGET")
        {
            Debug.Log("[Clock] Requested pulse count completed (position not sensed).");
        }
    }

    private void MarkCompleted(int zeroBasedIndex)
    {
        if (zeroBasedIndex < 0 || zeroBasedIndex >= PuzzleStatus.Length) return;
        PuzzleStatus[zeroBasedIndex] = 1;
        PuzzleIndex = Mathf.Max(PuzzleIndex, zeroBasedIndex + 1);
    }

    // Existing digital puzzle scripts can continue calling PuzzleCompleted(1..10).
    public void PuzzleCompleted(int puzzleNum)
    {
        switch (puzzleNum)
        {
            case 1: GhostAwaken(); break;
            case 2: BookmarkDone(); break;
            case 3: PictureArrange(); break;
            case 4: ClockDone(); break;
            case 5: BirdMap(); break;
            case 8: // Digital Light Switch finished: Shadow puzzle begins.
                //MarkCompleted(7);
                LightswitchDone();
                BeginShadowPuzzle();
                break;
            case 9: ShadowDone(); break;
            case 10: BoxUnlockDone(); break;
            default:
                if (puzzleNum >= 1 && puzzleNum <= 10)
                    MarkCompleted(puzzleNum - 1);
                break;
        }
    }

    // Puzzle 1: validated on Nano B (code 8,3,4,9).
    public void GhostAwaken()
    {
        if (PuzzleStatus[0] == 1) return;
        MarkCompleted(0);
        Send(ArduinoSerialHub.Device.Effects, "ARM,GHOST,0");
        if (!string.IsNullOrEmpty(GBscene) && SceneManager.GetSceneByName(GBscene).isLoaded)
            SceneManager.UnloadSceneAsync(GBscene);
        Debug.Log("Ghost Awaken completed by physical button grid.");
    }

    // Puzzle 2: after digital Bookmark completes, enable RFID scanning.
    public void BookmarkDone()
    {
        if (PuzzleStatus[1] == 1) return;
        MarkCompleted(1);
        if (storyItem != null) storyItem.SetActive(true);
        Send(ArduinoSerialHub.Device.RFID, "ARM,1");
        Debug.Log("Bookmark complete. All four RFID readers are now active.");
    }

    // Puzzle 3: Nano A confirms that all four RFID readers hold tags.
    public void PictureArrange()
    {
        if (PuzzleStatus[2] == 1) return;
        MarkCompleted(2);
        Send(ArduinoSerialHub.Device.RFID, "ARM,0");
        SetUVLight(true);
        Debug.Log("RFID picture puzzle complete. UV activated; RFID antennas off.");
    }

    // Function needs to be tweaked, UV lights only turn off after bird map
    private void SetPictureUVState(bool enabled)
    {
        isState2 = enabled;
        if (UVvisual != null) UVvisual.SetActive(enabled);
        Sprite[] source = enabled ? picUV : picNoUV;
        if (pictures == null || source == null) return;
        for (int i = 0; i < pictures.Length && i < source.Length; ++i)
        {
            if (pictures[i] == null || source[i] == null) continue;
            SpriteRenderer sr = pictures[i].GetComponent<SpriteRenderer>();
            if (sr != null) sr.sprite = source[i];
        }
    }

    public void SetUVLight(bool enabled)
    {
        uvOn = enabled;
        SetPictureUVState(enabled);
        Send(ArduinoSerialHub.Device.Effects, "LED,UV," + (enabled ? "1" : "0"));
    }

    public void SetDimLight(bool enabled)
    {
        DimLightVisual.SetActive(enabled);
    }

    public void SetWhiteLight(bool enabled)
    {
        WhiteLightVisual.SetActive(enabled);
        whiteOn = enabled;
        Send(ArduinoSerialHub.Device.Effects, "LED,SHADOW," + (enabled ? "1" : "0"));
    }

    // Puzzle 4: called by ClockPuzzleTest when digital clock reaches 3:30.
    public void ClockDone()
    {
        if (PuzzleStatus[3] == 1) return;
        MarkCompleted(3);
        SetUVLight(false);
        if (birdItem != null) birdItem.SetActive(true);
        RequestPhysicalClockTarget(solvedClockHour, solvedClockMinute);
        Debug.Log("Digital clock complete. UV off; physical clock target requested.");
    }

    private void RequestPhysicalClockTarget(int hour, int minute)
    {
        clockTargetHour = hour;
        clockTargetMinute = minute;
        clockTargetPending = true;
        if (clockHomed) SendClockTarget();
        else Debug.LogWarning("[Clock] Target queued until CLOCK,HOMED.");
    }

    private void SendClockTarget()
    {
        if (!clockTargetPending || !clockHomed) return;
        Send(ArduinoSerialHub.Device.Effects,
             $"CLOCK,TARGET,{clockTargetHour},{clockTargetMinute},0");
        clockTargetPending = false;
    }

    // Only call after manually setting the physical hands to that time.
    public void CalibratePhysicalClock(int hour, int minute, int second = 0)
    {
        clockHomed = false;
        clockHomeRequested = true;
        Send(ArduinoSerialHub.Device.Effects,
             $"CLOCK,HOME,{hour},{minute},{second}");
    }

    public void InitializePhysicalClockAtTwelve()
    {
        CalibratePhysicalClock(12, 0, 0);
    }

    //CLOCK
    public void SetPhysicalClockTarget(int hour, int minute, int second = 0)
    {
        if (PuzzleStatus[3] != 1) return;
        if (hour < 1 || hour > 12 || minute < 0 || minute > 59) return;
        RequestPhysicalClockTarget(hour, minute);
    }

    public void StopPhysicalClock()
    {
        Send(ArduinoSerialHub.Device.Effects, "CLOCK,STOP");
    }

    // Puzzle 5 not connected yet.
    public void BirdMap()
    {
        MarkCompleted(4);
        birdMapOutcome.SetActive(true);
    }

    // Puzzle 6: Typewriter
    // TypewriterKeyIn -> called when all letters typed and paper prints out, lets cat book be pressable
    public void TypewriterKeyIn()
    {
        if (catItem !=null) catItem.SetActive(true);
        // Would want to set the puzzle completion status to true here, but unsure if itll be used for when the book is clicked
            // Sub-boolean may be needed here to set the typewriter solved value to true (so dont need to retype in letters)
        catVisible = true;
        // Set cat book interactable
        catBook.GetComponent<Button>().interactable = catVisible;
    }
    // TypewriterDone -> called when cat book is clicked, typewriter puzzle completed
    public void TypewriterDone()
    {
        MarkCompleted(5);
        // Update visual of book
        catBook.GetComponent<SpriteRenderer>().sprite = catbookSprite[1];
        catBook.GetComponent<Button>().interactable = false;
        // Call to physical tech for book
    }

    // DrawerOpen -> called when the drawer is unlocked IN PHYSICAL SPACE
    // Temporarly hooked up to button besides drawer
    public void DrawerOpen() 
    {
        drawerOutcome.SetActive(true);
    }

    // LightSwitchOpen -> called when the light switch is opened (closed by default to stop puzzle jumping)
    // Temporarly hooked up to button besides
    public void LightSwitchOpen()
    {
        SwitchOpen = true;
        lightSwitchButton.GetComponent<Button>().interactable = SwitchOpen;
        lightSwitchButton.GetComponent<SpriteRenderer>().sprite = LSopen;
    }

    // LightswitchDone -> called when lightswitch box color cells correct
    public void LightswitchDone()
    {
        MarkCompleted(7);
        BeginShadowPuzzle();
    }

    // Shadow puzzle: turn on white LED when this puzzle starts.
    // Called automatically by PuzzleCompleted(8), or by a scene event.
    public void BeginShadowPuzzle()
    {
        SetDimLight(true);
        SetWhiteLight(true);
        Debug.Log("Shadow puzzle started. White LED ON.");
    }

    public void ShadowDone()
    {
        MarkCompleted(8);
        Debug.Log("Shadow puzzle complete.");
        FboxActive = true;
        boxButton.interactable = FboxActive;
        finalBoxButton.GetComponent<SpriteRenderer>().sprite = FBlight;
    }

    // Puzzle 10. Turn off UV as specified and finish the white light effect.
    public void BoxUnlockDone()
    {
        if (PuzzleStatus[9] == 1) return;
        MarkCompleted(9);
        SetUVLight(false);
        SetDimLight(false);
        SetWhiteLight(false);
        Debug.Log("Box unlocked. Both LEDs OFF.");
    }

    private void OnApplicationQuit()
    {
        StopPhysicalClock();
        SetUVLight(false);
        SetWhiteLight(false);
        Send(ArduinoSerialHub.Device.RFID, "ARM,0");
    }

[ContextMenu("Skip Bird Map")]
public void SkipBirdMap()
{
    PuzzleCompleted(5);
}

[ContextMenu("Skip Typewriter")]
public void SkipTypewriter()
{
    PuzzleCompleted(6);
}

[ContextMenu("Skip Mirror")]
public void SkipMirror()
{
    PuzzleCompleted(7);
}



[ContextMenu("Keypad Debug ON")]
public void EnableKeypadDebug()
{
    Debug.Log("[Unity] Enabling keypad debug");

    if (hub == null)
    {
        Debug.LogError("ArduinoSerialHub is not assigned!");
        return;
    }

    hub.Send(ArduinoSerialHub.Device.Effects, "GET");
    hub.Send(ArduinoSerialHub.Device.Effects, "GRID,DEBUG,1");
}

[ContextMenu("Keypad Debug OFF")]
public void DisableKeypadDebug()
{
    Debug.Log("[Unity] Disabling keypad debug");

    if (hub != null)
        hub.Send(ArduinoSerialHub.Device.Effects, "GRID,DEBUG,0");
}


}