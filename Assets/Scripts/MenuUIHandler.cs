using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MenuUIHandler : MonoBehaviour
{
	public Button startButton;
	public Button quitButton;

	public void StartGame()
	{
		SceneManager.LoadScene(1);
	}

	public void QuitGame() 
	{
#if UNITY_EDITOR
		EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
	}
}
