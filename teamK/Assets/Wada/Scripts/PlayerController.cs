using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    //0が現代　1が未来
    public static int Year = 0;

    //0が夏　1が冬
    public static int Season = 0;

    private CapsuleCollider2D col;
    private Rigidbody2D rb;

    public Sprite Man;
    public Sprite Boy;
    private SpriteRenderer sr;

    public float MoveSpeed = 5.0f;
    public float JumpPower = 10.0f;

    public bool isGrounded;
    public LayerMask groundLayer;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public GameObject GroundCheck;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Year = 0;
        Season = 0;
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<CapsuleCollider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.y <= -10)
        {
            transform.position = new Vector3(-8.15f, -2.9f, 0);
        }

        /*
        if (GoalControl.Clear == true)
        {
            Rigidbody2D rb = GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.angularVelocity = 0f;
                rb.simulated = false;
            }

            // 指定したスクリプトを停止
            enabled = false;
        }
        */

        //タイムチェンジ
        if (Keyboard.current.tKey.wasPressedThisFrame && isGrounded)
        {
            if (Year == 0)
            {
                Year = 1;
            }
            else if (Year == 1)
            {
                Year = 0;
            }
            Debug.Log("Year: " + PlayerController.Year);
            Debug.Log("Season: " + PlayerController.Season);
        }
        //シーズンチェンジ
        if (Keyboard.current.yKey.wasPressedThisFrame && isGrounded)
        {
            if (Season == 0)
            {
                Season = 1;
            }
            else if (Season == 1)
            {
                Season = 0;
            }
            Debug.Log("Year: " + PlayerController.Year);
            Debug.Log("Season: " + PlayerController.Season);
        }

        if (Year == 0)
        {
            GroundCheck.transform.localPosition = new Vector3(0.0f, -2.0f, 0.0f);
        }
        else if (Year == 1)
        {
            GroundCheck.transform.localPosition = new Vector3(0.0f, -2.7f, 0.0f);
        }

        //2.3 4.18

        if (Year == 0)
        {
            sr.sprite = Boy;
            col.size = new Vector2(
            col.size.x,
            4.18f
            );
        }
        if (Year == 1)
        {
            sr.sprite = Man;
            col.size = new Vector2(
            col.size.x,
            5.5f
            );
        }

        float move = 0.0f;

        // 左右移動
        if (Keyboard.current.aKey.isPressed)
        {
            move = -1.0f;
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            move = 1.0f;
        }

        rb.linearVelocity = new Vector2(
            move * MoveSpeed,
            rb.linearVelocity.y
        );

        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );

        // ジャンプ
        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded && Year == 0)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                JumpPower
            );
        }
    }
}
