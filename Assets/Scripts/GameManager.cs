using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
	public GameObject pauseScreen;

	private bool paused;
	private Animal selectedAnimal;

	// Start is called before the first frame update
	void Start()
	{
		
	}

	// Update is called once per frame
	void Update()
	{
		//Check if the user has pressed the ESC key
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			GamePaused();
		}

		if (Input.GetMouseButtonDown(0))
		{
			HandleSelection();
		}
	}


	void HandleSelection() // ABSTRACTION
	{ 
		Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
		RaycastHit hit;

		if (Physics.Raycast(ray, out hit)) 
		{ 
			Animal animal = hit.collider.GetComponent<Animal>();
			if (animal != null)
			{
				selectedAnimal = animal;
				animal.MakeSound();
			}
			else if (selectedAnimal != null) 
			{
				selectedAnimal.MoveTo(hit.point);
			}
		}
	}


	void GamePaused() // ABSTRACTION
	{
		if (!paused)
		{
			paused = true;
			pauseScreen.gameObject.SetActive(true);
			Time.timeScale = 0f;
		}
		else
		{
			paused = false;
			pauseScreen.gameObject.SetActive(false);
			Time.timeScale = 1f;
		}
	}
}
