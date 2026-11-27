using UnityEngine;

public class Movement : MonoBehaviour
{
    public float movementspeed = 7f;
    public float jumpforce = 5f;
    public float groundcheckradius = 0.2f;
    private Rigidbody2D rb;
    public Transform groundcheck;
    public LayerMask groundlayer;
    private bool isgrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    
    void Update()
    {
        float moveinput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveinput * movementspeed, rb.linearVelocity.y);

        if (Input.GetKeyDown(KeyCode.Space) && isgrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpforce);
        }
    }
    private void FixedUpdate()
    {
        isgrounded = Physics2D.OverlapCircle(groundcheck.position, groundcheckradius, groundlayer);
    }
}
