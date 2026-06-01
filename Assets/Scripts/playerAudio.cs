using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerAudio : MonoBehaviour
{
    public AudioSource airMove;
    private PlayerMovement playerExistance;
    bool airTrigger;
    bool playing;
    float startVolume;

    // Start is called before the first frame update
    void Start()
    {   
        playerExistance = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>();
        airTrigger = false;
        playing = false;
        startVolume = 0.01f;
        airMove.volume = 0;
    }

    void Update(){
        if(playerExistance.currSpeed > 30.00 && airTrigger == false){
            airTrigger = true;
            //Debug.Log("set to true");
        }
        else if(playerExistance.currSpeed <= 30.00 && airTrigger == true){
            airTrigger = false;
            startVolume = airMove.volume;
            playing = false;
            //Debug.Log("set to false");
        }
        if(airTrigger && playing == false){
            airMove.Play();
            playing = true;
        }
        if(playing && airMove.volume < .3f){
            airMove.volume += startVolume * Time.deltaTime / .5f;
            //Debug.Log(airMove.volume);
        }
        else if(playing == false && airMove.volume > 0f){
            airMove.volume -= startVolume * Time.deltaTime / .5f;
        }
        if(airMove.volume <= 0){
            airMove.Stop();
        }
    }
}
