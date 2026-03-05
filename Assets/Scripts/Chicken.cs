using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chicken : Animal
{
    public AudioClip chirp;

    AudioSource audioSource;



    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

	public override void Walk()
	{
        base.Walk();
	}

	public override void MakeSound()  // POLYMORPHISM
	{
        audioSource.PlayOneShot(chirp);
	}
}
