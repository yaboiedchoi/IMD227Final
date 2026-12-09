using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using UnityEngine.InputSystem;

public class NewGameTest : MonoBehaviour
{
    // singleton
    public static NewGameTest Instance { get; private set; }

    [SerializeField]
    private GameObject fishingManager;

    [SerializeField]
    private GameObject fishingPrefab;

    [SerializeField]
    private float time;
    [SerializeField] 
    public ItemManager itemManager;

    void Awake()
    {
        // destory if duplicate instance
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        // random time between 7 and 10 seconds
        ResetTimer();
    }

    // Update is called once per frame
    void Update()
    {
        if (fishingManager == null && time <= 0)
        {
            fishingManager = Instantiate(fishingPrefab);
        }
        // count down timer if bobber is out
        else if (time > 0 && FishingController.Instance.BobberOut)
        {
            time -= Time.deltaTime;
        }
    }

    public void ResetTimer()
    {
        time = 7 + (Random.value * 3);
    }
}
