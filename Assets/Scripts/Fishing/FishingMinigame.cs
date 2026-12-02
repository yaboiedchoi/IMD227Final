using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class FishingMinigame : MonoBehaviour
{
    [SerializeField]
    private float playerLoc;
    [SerializeField]
    private float playerSpeed;
    [SerializeField]
    private float centerLoc;
    [SerializeField]
    private float successEdge;
    [SerializeField]
    private float okEdge;
    [SerializeField]
    private float moveSpeed;
    [SerializeField]
    private uint score;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Random.InitState((int)(Random.value * 100));
        centerLoc = Random.value;
        playerLoc = centerLoc;

        score = 0;
    }

    // Update is called once per frame
    void Update()
    {
        // player update
        if (Keyboard.current.spaceKey.isPressed)
        {
            if (playerLoc < 1.0)
            {
                playerLoc += playerSpeed * Time.deltaTime;
            }
        }
        // space not pressed
        else
        {
            playerLoc -= playerSpeed * Time.deltaTime;
        }

        // randomly move around fish
        centerLoc += ((Random.value * 2f) - 1f) * moveSpeed * Time.deltaTime;

        // scoring
        if (playerLoc <= centerLoc + successEdge && playerLoc >= centerLoc - successEdge)
        {
            score += 100;
        }
        else if (playerLoc <= centerLoc + okEdge && playerLoc >= centerLoc - okEdge)
        {
            score += 50;
        }
    }
}
