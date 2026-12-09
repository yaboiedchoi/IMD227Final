using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    private GameObject player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // if player falls out of the world
        if (player.transform.position.y < -100)
        {
            // reset position back to spawn
            player.transform.position = new Vector3(5.22f, 1.97f, 0);
        }
    }
}
