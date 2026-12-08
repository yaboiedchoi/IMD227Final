using System;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerScore : MonoBehaviour
{
    // singleton
    public static PlayerScore Instance { get; private set; }

    // player score
    [SerializeField] 
    private uint score;

    // score property
    public uint Score
    {
        get;
        set;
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
        score = 0;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public override string ToString()
    {
        return "$" + score;
    }
}
