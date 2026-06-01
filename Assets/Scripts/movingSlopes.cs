using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class movingSlopes : MonoBehaviour
{
    private Buttons ButtonExistance;
    Animator animator;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        ButtonExistance = GameObject.FindGameObjectWithTag("button").GetComponent<Buttons>();
    }

    // Update is called once per frame
    void Update()
    {
        if (ButtonExistance.isMoving)
        {
           animator.SetBool("buttonP", true);
        }
    }
}
