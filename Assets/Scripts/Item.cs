using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "Scriptable Objects/Item")]
public class Item : ScriptableObject
{
    // GameObject that gets instantiated when the item gets fished up
    public GameObject itemPrefab;
    public string Name;
    public float Value;

    public void PrintAttributes()
    {
        Debug.Log("Name: " + Name + ", " + "Value: " + Value + "$");
    }
}
