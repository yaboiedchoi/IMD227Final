using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class FishingMinigame : MonoBehaviour
{
    // fishing values
    [SerializeField]
    private float playerLoc;
    [SerializeField]
    private float playerSpeed;
    [SerializeField]
    private float centerLoc;
    [SerializeField]
    private float sweetEdge;
    [SerializeField]
    private float sourEdge;
    [SerializeField]
    private float moveSpeed;
    [SerializeField]
    private float score;

    // ui values
    [SerializeField]
    private GameObject bar;
    [SerializeField]
    private GameObject player;
    
    [SerializeField]
    private GameObject sweetSpot;
    private RectTransform sweetSpotRect;

    [SerializeField]
    private GameObject sourSpot;
    private RectTransform sourSpotRect;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Random.InitState((int)(Random.value * 100));
        centerLoc = Random.value;
        playerLoc = centerLoc;

        score = 0;

        sweetSpotRect = sweetSpot.GetComponent<RectTransform>();
        sourSpotRect = sourSpot.GetComponent<RectTransform>();
    }

    // Update is called once per frame
    void Update()
    {
        // update all values for fishing
        UpdateValues();

        // update all UI elements
        UpdateDraw();
    }

    private void UpdateValues()
    {
        // player update
        // if spacebar is pressed, 
        if (Keyboard.current.spaceKey.isPressed)
        {
            // increase player location up to 1.0. set to 1.0 if it tries to go above
            if (playerLoc < 1.0)
            {
                playerLoc = Mathf.Min(playerLoc + (playerSpeed * Time.deltaTime), 1.0f);
            }
        }
        // space not pressed, and stops at 0. Set to 0 if it tries to go below. 
        else if (playerLoc >= 0.0)
        {
            playerLoc = Mathf.Max(playerLoc - (playerSpeed * Time.deltaTime), 0);
        }

        // randomly move around fishing sweet spot
        // value will be between -0.25 - 0.75, or -0.75 to 0.25, depending on centerLoc being on left or right half
        centerLoc += 
            (centerLoc >= 0.5f ? 
                // if centerLoc is above half
                // add somewhere between -0.75 to 0.25 to the value
                (Random.value - 0.75f) : 
                // if centerLoc is below half
                // add somewhere between -0.25 to 0.75 to the value
                (Random.value - 0.25f)
            // multiply by speed and time
            ) * moveSpeed * Time.deltaTime;

        // scoring
        // add 100 points per second of being inside the sweet spot
        if (playerLoc <= centerLoc + sweetEdge && playerLoc >= centerLoc - sweetEdge)
        {
            score += 100f * Time.deltaTime;
        }
        // add 50 points per second of being inside the sour spot
        else if (playerLoc <= centerLoc + sourEdge && playerLoc >= centerLoc - sourEdge)
        {
            score += 50f * Time.deltaTime;
        }
    }

    private void UpdateDraw()
    {
        // set x value of the player, using 0.0 - 1.0, map to -250.0 - 250.0
        player.transform.localPosition = new Vector3((playerLoc * 500f) - 250f, 
                                                     player.transform.localPosition.y, 
                                                     player.transform.localPosition.z);

        // get center loc range (-250 - 250)
        float centerLocBar = (centerLoc * 500f) - 250f;

        // set both zones, clamped to the bar edges at -250 and 250
        SetZone(sweetSpot, sweetSpotRect, centerLocBar, sweetEdge * 500f);
        SetZone(sourSpot, sourSpotRect, centerLocBar, sourEdge * 500f);
    }

    // positions a zone over a specific position
    private void SetZone(GameObject zone, RectTransform rect, float center, float halfWidth)
    {
        // calculate left and right positions, clamped at -250 and 250
        float left  = Mathf.Max(center - halfWidth, -250f);
        float right = Mathf.Min(center + halfWidth,  250f);

        // set left side location (rect has pivot of 0)
        zone.transform.localPosition = new Vector3(left,
                                                   zone.transform.localPosition.y,
                                                   zone.transform.localPosition.z);

        // set size of rect
        // set to 0 if the difference is negative
        rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, Mathf.Max(right - left, 0f));
    }
}
