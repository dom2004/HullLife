using UnityEngine;

public class PaddleController : MonoBehaviour
{
    public float speed = 5f;
    private float movement;

    void Update()
    {
        movement = Input.GetAxis("Vertical") * speed * Time.deltaTime; 
        transform.Translate(0, movement, 0);
    }
}
