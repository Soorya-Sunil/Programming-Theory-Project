using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public abstract class Animal : MonoBehaviour
{
	public bool isMoving { get; private set; }  // ENCAPSULATION
	public float moveSpeed;

	private Vector3 targetPos;

    // Update is called once per frame
    void FixedUpdate()
    {
        if (isMoving) 
        {
			transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);

            if (Vector3.Distance(transform.position, targetPos) < 0.1f)
			{  
                isMoving = false;
            }
        }
    }

    public void MoveTo(Vector3 position) 
    {
		targetPos = position;
        isMoving = true;
    }

    public virtual void MakeSound() 
    {
        Debug.Log("Animal makes sound");
    }
}
