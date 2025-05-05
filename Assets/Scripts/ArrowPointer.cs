using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowPointer : MonoBehaviour
{
    //Variables
    [SerializeField] 
    private Transform target;

    [SerializeField] 
    private Transform player;

    [SerializeField] 
    private Vector3 offset = new Vector3(0, 1.5f, 0);

    void Update()
    {
        //Arrow rotation logic. Looks for both player and target. If found, the arrow will stick to the top of the player and constantly pointing at the target gameobject. 
        if (target == null || player == null) return;

        transform.position = player.position + offset;

        Vector3 direction = target.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }
}
