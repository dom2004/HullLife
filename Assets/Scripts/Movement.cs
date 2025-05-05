using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Movement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private Vector3 targetPosition;
    private bool isMoving = false;
    private float moveStartTime;
    private float lastClickTime = 0f;
    private float clickCooldown = 0.5f;

    [SerializeField] private float moveDuration = 2f;
    [SerializeField] private LayerMask collisionLayer;

    private Animator anim;
    private Rigidbody2D rb;

    private Menu _menu;

    private void Start()
    {
        targetPosition = transform.position;
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    private void Update()
    {

        if (Input.GetMouseButtonDown(0) && Time.time - lastClickTime >= clickCooldown)
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            Vector3 mousePosition = Input.mousePosition;
            mousePosition.z = Camera.main.WorldToScreenPoint(transform.position).z;

            targetPosition = Camera.main.ScreenToWorldPoint(mousePosition);
            targetPosition.z = transform.position.z;

            isMoving = true;
            moveStartTime = Time.time;
            lastClickTime = Time.time;
        }
    }

    private void FixedUpdate()
    {
        if (isMoving)
        {
            Vector2 direction = ((Vector2)targetPosition - rb.position).normalized;
            float distance = speed * Time.fixedDeltaTime;

            // Raycast for collisions
            RaycastHit2D hit = Physics2D.CircleCast(rb.position, 0.2f, direction, distance, collisionLayer);

            if (hit.collider == null)
            {
                Vector2 newPosition = Vector2.MoveTowards(rb.position, targetPosition, distance);
                rb.MovePosition(newPosition);

                // Move animation update here
                anim.SetFloat("moveX", direction.x);
                anim.SetFloat("moveY", direction.y);
                anim.SetBool("isMoving", true);
            }
            else
            {
                Debug.Log("Movement blocked by: " + hit.collider.name);
                isMoving = false;
                anim.SetBool("isMoving", false);
            }

            if (Vector2.Distance(rb.position, targetPosition) < 0.01f || Time.time - moveStartTime >= moveDuration)
            {
                isMoving = false;
                anim.SetBool("isMoving", false);
            }
        }
    }

    public void CancelMovement()
    {
        isMoving = false;
        targetPosition = transform.position;
        anim.SetBool("isMoving", false);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Collided with: " + collision.gameObject.name);
    }
}