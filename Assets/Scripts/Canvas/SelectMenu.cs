using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SelectMenu : MonoBehaviour
{
    [SerializeField] private Canvas CanvasOff;
    [SerializeField] private Canvas CanvasOn;

    public void returnToMain()
    {
        CanvasOn.GetComponent<Canvas>().enabled = true;
        CanvasOff.GetComponent<Canvas>().enabled = false;
    }

    public void level1Start()
    {
        SceneManager.LoadScene("Room1Scene");
    }

    public void level2Start()
    {
        SceneManager.LoadScene("Room2Scene");
    }

    public void level3Start()
    {
        SceneManager.LoadScene("Room3Scene");
    }

    public void level4Start()
    {
        SceneManager.LoadScene("Room4Scene");
    }

    public void level5Start()
    {
        SceneManager.LoadScene("Room5Scene");
    }

    public void level6Start()
    {
        //Debug.Log("THERE IS No LEVLE 6 STop");
        SceneManager.LoadScene("Room6Scene");
    }
}
