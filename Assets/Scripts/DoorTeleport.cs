using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorTeleport : MonoBehaviour
{
    [SerializeField]
    private Transform player;

    [SerializeField]
    private Transform teleportDestination;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Teleport Triggered");

        // Check if the object that entered the trigger is the player
        if (other.CompareTag("Player"))
        {
            Debug.Log("Teleporting Player");
            other.transform.position = teleportDestination.position;

            // Cancel the player's movement
            other.GetComponent<Movement>()?.CancelMovement();
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
