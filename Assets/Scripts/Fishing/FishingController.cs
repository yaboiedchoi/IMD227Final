using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class FishingController : MonoBehaviour
{
    public static FishingController Instance { get; private set;}

    [SerializeField]
    private bool bobberOut;

    [SerializeField]
    private PlayerMovement pm;

    // bobber default location
    private Vector3 defaultLocation;


    // bobber
    [SerializeField]
    private GameObject bobber;
    private Rigidbody bobberRb;

    // camera
    [SerializeField]
    private Camera camera;

    [SerializeField]
    private float throwForce;


    // properties
    public bool BobberOut
    {
        get { return bobberOut; }
        set
        {
            // only do anything if disabling bobber
            if (!value)
            {
                bobberOut = false;
                DisableRB();
                // bring back bobber
                bobber.transform.localPosition = defaultLocation;
                // re enable player movement
                pm.enabled = true;
            }
            else
            {
                Debug.LogWarning("Unable to enable bobber using property!");
            }
        }
    }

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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bobberOut = false;
        defaultLocation = bobber.transform.localPosition;

        bobberRb = bobber.GetComponent<Rigidbody>();

        DisableRB();
    }

    // Update is called once per frame
    void Update()
    {
        // toggle bobber throw
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            bobberOut = !bobberOut;

            // get default location
            //defaultLocation = bobber.transform.position;

            // if bobber is true, disable player movement
            pm.enabled = !bobberOut;

            // if you threw out the bobber
            if (bobberOut)
            {
                EnableRB();
                // throw out bobber
                bobberRb.AddForce(camera.transform.forward * throwForce, ForceMode.Impulse);
            }
            else
            {
                DisableRB();
                // bring back bobber
                bobber.transform.localPosition = defaultLocation;
            }
        }

        if (bobberOut && bobber.transform.position.y < 0)
        {
            bobber.transform.position = new Vector3(bobber.transform.position.x, 
                                                    0,
                                                    bobber.transform.position.z);
            bobberRb.linearVelocity = Vector3.zero;
            bobberRb.angularVelocity = Vector3.zero;
        }
    }

    private void EnableRB()
    {
        bobberRb.isKinematic = false;
        bobberRb.detectCollisions = true;
    }

    private void DisableRB()
    {
        bobberRb.isKinematic = true;
        bobberRb.detectCollisions = false;
    }
}
