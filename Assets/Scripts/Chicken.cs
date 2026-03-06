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

	public override void MakeSound()  // POLYMORPHISM
	{
        audioSource.PlayOneShot(chirp);
	}
}
