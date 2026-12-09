using UnityEngine;

public class ItemManager : MonoBehaviour
{   
    const float spinTime = 3f;
    GameObject newGameObject = null;

    private void Update() 
    {
        if (newGameObject != null)
        {
            // Rotates around 90* a Second around the Y axis
            newGameObject.transform.Rotate(0, 90f * Time.deltaTime, 0);
        }
    }

    public void CreateItem(GameObject prefab)
    {
        // Creates the newGameObject as a child of the Empty GameObject. This puts it in front of the camera.
        newGameObject = Instantiate(prefab, transform);

        // Destroys the GameObject after spinTime seconds
        Destroy(newGameObject, spinTime);
    }
}
