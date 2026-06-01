using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurnObjectOff : MonoBehaviour
{
    public GameObject objectToActivate;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "PlayerObj") // Check for player collision
        {
            objectToActivate.SetActive(false);
        }
    }
}
