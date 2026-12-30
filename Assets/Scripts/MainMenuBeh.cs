using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class MainMenuBeh : MonoBehaviour
{
    private int _samplescene = 1;

    public void ToGame()
    {
        SceneManager.LoadScene(_samplescene);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}