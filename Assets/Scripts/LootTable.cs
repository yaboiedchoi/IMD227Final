using UnityEngine;

public class LootTable : MonoBehaviour
{
    public static LootTable instance = null;
    public Item[] commonItems;
    public Item[] uncommonItems;
    public Item[] rareItems;

    public enum Rarity
    {
        Rare,
        Uncommon,
        Common
    }

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
    }

    public Item GetItem(Rarity rarity)
    {   
        Item newDrop = null;

        switch (rarity)
        {   
            // Random.Range is maxEclusive
            case Rarity.Common:
                newDrop = commonItems[Random.Range(0, commonItems.Length)];
                break;
            case Rarity.Uncommon:
                newDrop = uncommonItems[Random.Range(0, uncommonItems.Length)];
                break;
            case Rarity.Rare:
                newDrop = rareItems[Random.Range(0, rareItems.Length)];
                break;
            default:
                Debug.Log("Unknown Rarity Spotted");
                break;
        }

        return newDrop;
    }
}
