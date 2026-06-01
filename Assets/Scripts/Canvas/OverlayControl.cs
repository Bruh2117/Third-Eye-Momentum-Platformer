using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class overlayControl : MonoBehaviour
{

    [SerializeField] private Canvas CanvasOff;
    [SerializeField] private Canvas CanvasOn;

    // Start is called before the first frame update
    void Start()
    {
        CanvasOn.GetComponent<Canvas>().enabled = true;
        CanvasOff.GetComponent<Canvas>().enabled = false;
    }
}
