using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{

    private string[] behaviours = { "Kind", "Rude" };

    void Start()
    {
        Array.FindAll(behaviours, FindMe);
    }

    static bool FindMe(string b) => b == "Pompus";
    void Update()
    {
        
    }

    void FixedUpdate()
    {
        
    }
}