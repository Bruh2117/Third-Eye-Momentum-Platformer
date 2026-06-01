using UnityEngine;

public class Buttons : MonoBehaviour
{
    public bool isMoving = false; // Flag to track if the platform is moving
    Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player" && !isMoving) // Check for player collision and if not already moving
        {
            isMoving = true;
            animator.SetBool("Pressed", true);
        }
    }

}