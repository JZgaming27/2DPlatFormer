using System.Collections;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class Movement : MonoBehaviour
{
    public int health = 100;
    public int coins;
    public float movementspeed = 7f;
    public float jumpforce = 5f;
    public float groundcheckradius = 0.2f;
    private Rigidbody2D rb;
    public AudioClip jumpclip;
    public AudioClip hurtclip;
    public Image healthImage;
    public Transform groundcheck;
    public LayerMask groundlayer;
    private bool isgrounded;

    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private AudioSource audiosource;

    public int extraJumpsValue = 1;
    private int extrajumps;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        audiosource = GetComponent<AudioSource>();

        extrajumps = extraJumpsValue;
       
    }

    
    void Update()
    {
        float moveinput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveinput * movementspeed, rb.linearVelocity.y);

        if (isgrounded)
        {
            extrajumps = extraJumpsValue;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isgrounded)
            {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpforce);
                PlaySFX(jumpclip);
            }
            else if(extrajumps >0)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpforce);
                extrajumps--;
                PlaySFX(jumpclip);
            }


        }
        spriteRenderer.flipX = (rb.linearVelocity.x ) < 0f;
        SetAnimation(moveinput);
        healthImage.fillAmount = health / 100f;
    }
    private void FixedUpdate()
    {
        isgrounded = Physics2D.OverlapCircle(groundcheck.position, groundcheckradius, groundlayer);
    }
    private void SetAnimation(float moveinput)
    {
        if (isgrounded)
        {
            if (moveinput == 0)
            {
                animator.Play("Player_Idle");
            }
            else
            {
                animator.Play("Player_Run");
            }
        }
        else
        {


            if (rb.linearVelocityY > 0)
            {
                animator.Play("Player_Jump");
            }
            else
            {
                animator.Play("Player_fall");
            }
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "damage") 
        {
            PlaySFX(hurtclip);
            health -= 25;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpforce);
            StartCoroutine(BlinkRed());
            if (health <= 0)
            {
                Die();
            }
        }
    }
    private IEnumerator BlinkRed()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = Color.white;

    }
    private void Die()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
    public void PlaySFX(AudioClip audioclip, float volume = 1f)
    {
        audiosource.clip = audioclip;
        audiosource.volume = volume;
        audiosource.Play();
    }
}
