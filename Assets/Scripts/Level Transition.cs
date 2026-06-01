using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

public class LevelTransition : MonoBehaviour
{
    public int level = 1;
    void Start()
    {
        
    }

    // Change level based on current level
    void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            switch(level)
            {
                case 1:
                    StartCoroutine(WaitForSceneLoad(1));
                    break;
                case 2:
                    StartCoroutine(WaitForSceneLoad(2));
                    break;
                case 3:
                    StartCoroutine(WaitForSceneLoad(3));
                    break;
                case 4:
                    StartCoroutine(WaitForSceneLoad(4));
                    break;
                case 5:
                    StartCoroutine(WaitForSceneLoad(5));
                    break;
                case 6:
                    StartCoroutine(WaitForSceneLoad(6));
                    break;
                case 7:
                    StartCoroutine(WaitForSceneLoad(7));
                    break;
            }
            
        }
    }
    private IEnumerator WaitForSceneLoad(int n) {
        switch(n){
            case 1:
                yield return new WaitForSeconds(3);
                SceneManager.LoadScene("Room1Scene");
                break;
            case 2:
                yield return new WaitForSeconds(3);
                SceneManager.LoadScene("Room2Scene");
                break;
            case 3:
                yield return new WaitForSeconds(3);
                SceneManager.LoadScene("Room3Scene");
                break;
            case 4:
                yield return new WaitForSeconds(3);
                SceneManager.LoadScene("Room4Scene");
                break;
            case 5:
                yield return new WaitForSeconds(3);
                SceneManager.LoadScene("Room5Scene");
                break;
            case 6:
                yield return new WaitForSeconds(3);
                SceneManager.LoadScene("Room6Scene");
                break;
            case 7:
                yield return new WaitForSeconds(5);
                SceneManager.LoadScene("CreditScene");
                break;
        }
    }
}
