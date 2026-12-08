using UnityEngine;
using UnityEngine.InputSystem;

public class NewGameTest : MonoBehaviour
{
    [SerializeField]
    private GameObject fishingManager;

    [SerializeField]
    private GameObject fishingPrefab;

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.nKey.wasPressedThisFrame && fishingManager == null)
        {
            fishingManager = Instantiate(fishingPrefab);
        }
    }
}
