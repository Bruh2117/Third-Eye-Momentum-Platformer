using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class textController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI myText;
    private PlayerMovement playerExistance;
    void Start(){
        playerExistance = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>();
    }
    
    void Update(){
        myText.text = playerExistance.currSpeed.ToString("F3");
    }
}
