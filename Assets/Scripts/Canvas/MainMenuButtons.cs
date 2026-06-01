using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuButton : MonoBehaviour
{
    [SerializeField] private Canvas CanvasOff;
    [SerializeField] private Canvas CanvasOn;

    public void startGame(){
        SceneManager.LoadScene("Room1Scene");
    }

    public void levelSelect()
    {
        CanvasOn.GetComponent<Canvas>().enabled = true;
        CanvasOff.GetComponent<Canvas>().enabled = false;
    }

    public void enterCredits()
    {
        SceneManager.LoadScene("creditScene");
    }

    public void doExitGame()
    {
        Application.Quit();
    }
}
