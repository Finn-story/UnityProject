using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public enum Direction
    {
        Up,
        Right,
        Left
    }
    public Direction dir;
    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sr;
    private PlayerInput playerInput;
    private BoxCollider2D coll;
    [Header("Player Score Settings")]
    public int stepPoints;
    private int pointResult; // Player's score
    [Header("Player Jump Settings")]
    public float jumpDistance;
    private float moveDistance;
    private bool buttonHeld, isJump, canJump;
    private Vector2 destination;
    private Vector2 touchPosition;
    private RaycastHit2D[] result = new RaycastHit2D[3];
    private bool isDead = false; // Track if the player is dead
    [SerializeField] TerrainManager terrainManager; // Reference to the TerrainManager
    [Header("Player LongJump Direction")]
    public SpriteRenderer sign;
    public Sprite[] signSprites = new Sprite[3]; // 0: up, 1: left, 2: right

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        playerInput = GetComponent<PlayerInput>();
        coll = GetComponent<BoxCollider2D>();
    }

    // 在类里加两个字段，用来配置“多久以后加速”以及“加速到几倍”
    [Header("运行一段时间后加速")]
    [Tooltip("几秒以后开始加速")]
    public float speedUpDelay = 30f;     // 默认 30 秒后加速
    [Tooltip("加速到几倍速")]
    public float speedUpMultiplier = 1.5f; // 默认 1.5 倍速

    private void Start()
    {
        // 启动计时协程
        StartCoroutine(SpeedUpAfterDelay());
    }

    /// <summary>
    /// 延迟 speedUpDelay 秒后把游戏速度提升 speedUpMultiplier 倍
    /// </summary>
    private IEnumerator SpeedUpAfterDelay()
    {
        yield return new WaitForSecondsRealtime(speedUpDelay); // 注意 Realtime，不受 timeScale 影响
        Time.timeScale = speedUpMultiplier;
        Debug.Log($"游戏已加速到 {speedUpMultiplier} 倍速");
    }
    private void Update()
    {
        if (isDead)
        {
            DisableInput();
            return; // Exit early if the player is dead
        }
        if (canJump)
        {
            TriggerJump();
        }
    }
    private void FixedUpdate()
    {
        if (isJump)
            rb.position = Vector2.Lerp(transform.position, destination, 0.134f);
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if(!isJump && collision.CompareTag("Water"))
        {
            Physics2D.RaycastNonAlloc(transform.position + Vector3.up * 0.1f, Vector2.zero, result);
            bool inWater = true;
            foreach (var hit in result)
            {
                if (hit.collider == null) continue;
                if (hit.collider != null && hit.collider.CompareTag("Wood"))
                {
                    transform.SetParent(hit.collider.transform);
                    inWater = false;
                }
            }
            //gameover
            if(inWater && !isJump)
            {
                // Handle game over logic here
                isDead = true;
            }
        }
        if (collision.CompareTag("Border") || collision.CompareTag("Car"))
        {
            //gameover
            isDead = true;
        }
        if(!isJump && collision.CompareTag("Obstacle"))
        {
            //gameover
            isDead = true;
        }
        if (isDead) 
        {    
            EventHandler.CallGameOverEvent(); // boardcast gameover
            coll.enabled = false;
        }
    }

    #region INPUT ACTIONS
    public void Jump(InputAction.CallbackContext context)
    {
        if (context.performed && !isJump) // or context.phase == InputActionPhase.Performed
        {
            moveDistance = jumpDistance;
            canJump = true;
            AudioManager.instance.SetJumpClip(0);
        }
        if (dir == Direction.Up && context.performed && !isJump)
        {
            pointResult += stepPoints;
        }
    }
    public void LongJump(InputAction.CallbackContext context)
    {
        if (context.performed && !isJump)
        {
            moveDistance = jumpDistance * 2; // Example logic for long jump
            buttonHeld = true;
            AudioManager.instance.SetJumpClip(1);
            sign.gameObject.SetActive(true); // Show the sign for long jump
        }
        if (context.canceled && buttonHeld && !isJump)
        {
            sign.gameObject.SetActive(false); // Hide the sign when the button is released
            if (dir == Direction.Up) 
                pointResult += stepPoints * 2; // Double points for long jump
            // execute LongJump
            buttonHeld = false;
            canJump = true;
        }
    }
    public void GetTouchPosition(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            touchPosition = Camera.main.ScreenToWorldPoint(context.ReadValue<Vector2>());
            //Debug.Log("Touch position: " + touchPosition);
            var offset = ((Vector3)touchPosition - transform.position).normalized;
            //Debug.Log("Offset: " + offset);
            if (Mathf.Abs(offset.x) <= 0.9f)
            {
                dir = Direction.Up;
                sign.sprite = signSprites[0]; // Set sprite for up direction
            }
            else if(offset.x < 0)
            {
                dir = Direction.Left;
                if(transform.localScale.x == -1)
                    sign.sprite = signSprites[2]; // Set sprite for left direction when flipped
                else
                    sign.sprite = signSprites[1]; // Set sprite for left direction
            }
            else if(offset.x > 0)
            {
                dir = Direction.Right;
                if (transform.localScale.x == -1)
                    sign.sprite = signSprites[1]; // Set sprite for right direction when flipped
                else
                    sign.sprite = signSprites[2]; // Set sprite for right direction
            }
        }
    }
    #endregion
    /// <summary>
    /// 触发执行跳跃动画
    /// </summary>
    private void TriggerJump()
    {
        canJump = false;
        switch (dir)
        {
            case Direction.Up:
                anim.SetBool("isSide", false);
                destination = new Vector2(transform.position.x, transform.position.y + moveDistance);
                transform.localScale = Vector3.one; // Reset scale to default
                break;
            case Direction.Left:
                anim.SetBool("isSide", true);
                destination = new Vector2(transform.position.x - moveDistance, transform.position.y);
                transform.localScale = Vector3.one; // Flip the sprite to face left
                break;
            case Direction.Right:
                anim.SetBool("isSide", true);
                destination = new Vector2(transform.position.x + moveDistance, transform.position.y);
                transform.localScale = new Vector3(-1, 1, 1); // Ensure the sprite is facing right
                break;
        }
        anim.SetTrigger("Jump");
    }
    #region Animation Events
    public void JumpAnimationEvent()
    {
        AudioManager.instance.SFXSourcePlay();
        isJump = true;
        sr.sortingLayerName = "Front";
        transform.SetParent(null);
    }
    public void JumpEndAnimationEvent()
    {
        isJump = false;
        sr.sortingLayerName = "Middle";
        if(dir == Direction.Up && !isDead)
        {
            //terrainManager.CheckPosition(); // Check if terrain needs to be spawned after jumping up
            EventHandler.CallGetPointEvent(pointResult);
        }
    }
    #endregion
    private void DisableInput()
    {
        playerInput.enabled = false;
    }
}