using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControlls : MonoBehaviour
{
    Rigidbody2D rb;
    public float Speed;
    public Vector2 inputDir;

    public float MagnetRadius;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb= GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocityX = inputDir.x*Speed;
    }
    public void OnMove(InputAction.CallbackContext context)
    {
        inputDir = context.ReadValue<Vector2>();
        
    }
    public void MagnetOn()
    {
        bool Magnetclsoe = Physics2D.OverlapCircle(transform.position, MagnetRadius, 0);
        Debug.Log(Magnetclsoe);
    }
}
