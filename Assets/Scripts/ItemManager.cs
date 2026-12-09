using UnityEngine;

public class ItemManager : MonoBehaviour
{   
    const float spinTime = 3f;
    GameObject newGameObject = null;

    private void Update() 
    {
        if (newGameObject != null)
        {
            newGameObject.transform.Rotate(0, 90f * Time.deltaTime, 0);
            // newGameObject.transform.Rotate(90f * Time.deltaTime, 0, 0);
        }
    }

    public void CreateItem(GameObject prefab)
    {
        newGameObject = Instantiate(prefab, transform);
        Destroy(newGameObject, spinTime);
    }
}
