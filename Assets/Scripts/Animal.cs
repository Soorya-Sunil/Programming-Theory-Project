using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Animal : MonoBehaviour
{
    public float moveSpeed;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public virtual void Walk() 
    { 
        moveSpeed = 10.0f;
    }

    public virtual void MakeSound() 
    {
        Debug.Log("Animal makes sound");
    }
}
