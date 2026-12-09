using System.Drawing;
using Unity.Burst.Intrinsics;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.UI;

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

    [SerializeField]
    private GameObject player;
    
    [SerializeField]
    private GameObject sweetSpot;
    private RectTransform sweetSpotRect;

    [SerializeField]
    private GameObject sourSpot;
    private RectTransform sourSpotRect;

    // perlin noise
    private float seed;
    private float time;

    // text UI
    [SerializeField]
    private Text scoreText;
    private string catchText;

    // total fishing time
    [SerializeField]
    private float fishingTime;

    // fishing time UI
    [SerializeField]
    private RectTransform timerRect;

    // LootTable
    private LootTable lootTable;
    private NewGameTest newGameTest;
    private bool shouldUpdate = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // setup perlin noise
        seed = UnityEngine.Random.value * 1000f;
        time = 0f;

        // using 2D perlin noise not 1D because the fishing minigame 
        // should be different every time
        centerLoc = Mathf.PerlinNoise(seed, time);
        playerLoc = centerLoc;

        // init
        score = 0;
        catchText = "";

        // get rect objects
        sweetSpotRect = sweetSpot.GetComponent<RectTransform>();
        sourSpotRect = sourSpot.GetComponent<RectTransform>();

        lootTable = LootTable.instance;
        newGameTest = NewGameTest.Instance;

    }

    // Update is called once per frame
    void Update()
    {
        if (shouldUpdate)
        {
            // update the game logic (loot table and timer)
            UpdateGame();

            // if game is active
            if (fishingTime >= 0)
            {
                // update all values for fishing
                UpdateValues();

                // update all bar UI elements
                UpdateDraw();

                // update timer UI
                UpdateTimerUI();
            }

            // update score UI
            UpdateScore();
        }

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
        // value will wander around middle
        time += moveSpeed * Time.deltaTime;
        centerLoc = Mathf.PerlinNoise(seed, time);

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
    
    // update score ui
    private void UpdateScore()
    {
        scoreText.text = (int)score + " Points" + "\n" + catchText;
    }

    private void UpdateGame()
    {
        // count down time fishing
        if (fishingTime >= 0)
            fishingTime -= Time.deltaTime;
        // when fishing time is up
        else
        {   
            shouldUpdate = false;
            Item loot = null; 
            // figure out loot
            // TODO: implement loot tables

            // rare
            if (score >= 400)
            {
                catchText = "Rare Catch!";
                // rare logic
                loot = lootTable.GetItem(LootTable.Rarity.Rare);
            }
            // uncommon
            else if (score >= 250)
            {
                catchText = "Uncommon Catch!";
                // uncommon logic
                loot = lootTable.GetItem(LootTable.Rarity.Uncommon);
            }
            // common
            else
            {
                catchText = "Common Catch!";
                // common logic
                loot = lootTable.GetItem(LootTable.Rarity.Common);
            }

            loot.PrintAttributes();
            newGameTest.itemManager.CreateItem(loot.itemPrefab);

            // reset the timer 
            NewGameTest.Instance.ResetTimer();
            // bring back bobber
            FishingController.Instance.BobberOut = false;
            // destroy itself after 3 seconds
            Destroy(gameObject, 3.0f);
        }
    }



    private void UpdateTimerUI()
    {
        timerRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, fishingTime * 100f);
    }
}
