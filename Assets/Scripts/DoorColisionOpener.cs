using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorColisionOpener : MonoBehaviour
{
    public Animator animator;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "PlayerObj") // Check for player collision
        {
            animator.SetBool("Open", true);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.name == "PlayerObj") // Check for player collision
        {
            animator.SetBool("Open", false);
        }
    }
}
