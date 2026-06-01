using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class pauseController : MonoBehaviour
{

    [SerializeField] private Canvas CanvasHUD;
    [SerializeField] private Canvas CanvasPause;

    // Start is called before the first frame update
    void Awake()
    {
        // turn off the pause menu and turn on the hud
        CanvasPause.GetComponent<Canvas>().enabled = false;
        Debug.Log("Turn off pause menu");
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            CanvasHUD.GetComponent<Canvas>().enabled = false;
            CanvasPause.GetComponent<Canvas>().enabled = true;
            Time.timeScale = 0;
        }
    }

    public void resumeGame(){
        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        CanvasHUD.GetComponent<Canvas>().enabled = true;
        CanvasPause.GetComponent<Canvas>().enabled = false;
    }

    public void exitGame(){
        CanvasPause.GetComponent<Canvas>().enabled = false;
        CanvasHUD.GetComponent<Canvas>().enabled = true;
        Time.timeScale = 1;
        SceneManager.LoadScene("MainMenu");
    }
}
