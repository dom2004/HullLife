using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{
    //Variables
    [SerializeField] private float speed = 5f;

    [SerializeField] private Vector3 targetPosition;
    private bool isMoving = false;
    private float moveStartTime;
    private float lastClickTime = 0f;
    private float clickCooldown = 0.5f;

    [SerializeField] private float moveDuration = 2f;

    private Animator anim;

    [SerializeField] private LayerMask collisionLayer; //LayerMask for the "Collider" layer

    void Start()
    {
        //Sets targetPosition variable as transform.position
        targetPosition = transform.position;

        //Set animator game component to its own variable
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        //Left mouse button down logic. Move towards where you click. 
        if (Input.GetMouseButtonDown(0) && Time.time - lastClickTime >= clickCooldown)
        {
            Vector3 mousePosition = Input.mousePosition;
            mousePosition.z = Camera.main.WorldToScreenPoint(transform.position).z;

            Vector3 potentialTargetPosition = Camera.main.ScreenToWorldPoint(mousePosition);
            potentialTargetPosition.z = transform.position.z;

            //Check for collision before setting the target position
            if (!IsCollision(potentialTargetPosition))
            {
                targetPosition = potentialTargetPosition;
                isMoving = true;
                moveStartTime = Time.time;
                lastClickTime = Time.time;
            }
        }

        if (isMoving)
        {
            Vector3 direction = (targetPosition - transform.position).normalized;

            //Sets animator bools and floats in blend tree to each movement direction
            anim.SetFloat("moveX", direction.x);
            anim.SetFloat("moveY", direction.y);
            anim.SetBool("isMoving", true);

            transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

            if (Vector3.Distance(transform.position, targetPosition) < 0.01f ||
                Time.time - moveStartTime >= moveDuration)
            {
                isMoving = false;
                anim.SetBool("isMoving", false);
            }
        }
    }

    //Function to cancel movement for teleporting.
    public void CancelMovement()
    {
        isMoving = false;
        targetPosition = transform.position;
        anim.SetBool("isMoving", false);
    }

    //Function to check for collisions at the target position
    private bool IsCollision(Vector3 targetPos)
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, (targetPos - transform.position).normalized, Vector3.Distance(transform.position, targetPos), collisionLayer);
        return hit.collider != null;
    }
}
