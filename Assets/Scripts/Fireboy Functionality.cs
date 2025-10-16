using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class FireboySimpleController : MonoBehaviour
{
   
    // I watched a few yotube videos aas to what raw numbers would fit best for this 2D game. 
    [Header("Movement")]
    public float moveSpeed = 7f;

    [Header("Jump")]
    public float jumpForce = 14f;
    public Transform groundCheck;        
    public float groundCheckRadius = 0.15f;
    public LayerMask groundLayer;         
    Rigidbody2D rb;
    bool isGrounded;

    //Thus is the setup of the rigid body component 
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    
    
    //Hardcoded key controls
    void Update()
    {
        float inputX = 0f;
        if (Input.GetKey(KeyCode.LeftArrow))  inputX = -1f;
        if (Input.GetKey(KeyCode.RightArrow)) inputX =  1f;

        rb.velocity = new Vector2(inputX * moveSpeed, rb.velocity.y);

        if (inputX != 0) transform.localScale = new Vector3(Mathf.Sign(inputX), 1f, 1f);


        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        if (isGrounded && Input.GetKeyDown(KeyCode.UpArrow))
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }
    }
}
