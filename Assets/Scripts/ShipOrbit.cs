using UnityEngine;

public class ShipOrbit : MonoBehaviour
{
    public float degreesPerSecond = 3f; //smaller number = slower

    public int direction = -1; // 1 for clockwise -1 for counterclockwise

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0f, degreesPerSecond * direction * Time.deltaTime, 0f); // rotates around y axis by speed, direction and time passed
    }
}
