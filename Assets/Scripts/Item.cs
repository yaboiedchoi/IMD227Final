using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "Scriptable Objects/Item")]
public class Item : ScriptableObject
{
    public string Name;
    public float Value;

    public void PrintAttributes()
    {
        Debug.Log("Name: " + Name + ", " + "Value: " + Value + "$");
    }
}
