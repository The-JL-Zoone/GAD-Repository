using UnityEngine;
using UnityEngine.InputSystem;

public class Squarey : MonoBehaviour
{
    public float playerspeed = 3;
    float currentspeed = 0;
    public Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
        {
            rb.linearVelocity = new Vector2(-playerspeed, rb.linearVelocityY);
        }else if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
        {
            rb.linearVelocity = new Vector2(playerspeed, rb.linearVelocityY);
        }
        else
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocityY);
        }
    }
}
