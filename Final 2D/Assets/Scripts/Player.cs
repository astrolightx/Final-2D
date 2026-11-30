using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject _kickLeft;
    [SerializeField] private GameObject _kickRight;
    [SerializeField] private GameController _gameController;
    // Add member variables to store references to this GameObject's 
    //      Rigidbody, Animator, and SpriteRenderer.
    private Rigidbody2D _rb;
    private Animator _animator;
    private SpriteRenderer _spriteRenderer;
    [SerializeField] private float _speed;
    [SerializeField] private float _jump;

    private bool _facingLeft;
    private bool _isGrounded;
    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _rb = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }
    // ------------------------------------------------------------------------
    // Add a built-in UNITY METHOD that runs EVERY FRAME.
        // Detect input to move player left/right, jump, and kick
        // Change character facing with SpriteRenderer.flipX value
        // Set animation parameters 
        private void Update()
    {
        float moveInput = Input.GetAxisRaw("Horizontal");
        if (moveInput < 0)
        {
            _spriteRenderer.flipX = true;
            _facingLeft = true;
        }
        else if (moveInput > 0)
        {
            _spriteRenderer.flipX = false;
            _facingLeft = false;
        }
        if (Input.GetKeyDown(KeyCode.W) && _isGrounded)
        {
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _jump);
            _isGrounded = false;
            _animator.SetBool("IsJumping", true);
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Kick();
        }
        _rb.linearVelocity = new Vector2(moveInput * _speed, _rb.linearVelocity.y);
        _animator.SetFloat("Speed", Mathf.Abs(moveInput));
    }
    // ------------------------------------------------------------------------
    private void Kick()
    {
        // Set animation parameter.
        _animator.SetTrigger("Kick");
        // Either activate left or right kick based on character facing
        if (_facingLeft)
        {
            _kickLeft.SetActive(true);
            _kickRight.SetActive(false);
        }
        else
        {
            _kickLeft.SetActive(false);
            _kickRight.SetActive(true);
        }
    }

    // ------------------------------------------------------------------------
    // Use a built-in Unity method to detect COLLISION.
    // Use this to avoid allowing the Player to double jump- they should
    //      collide with an object with the Ground tag before being able to
    //      jump again.
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            _isGrounded = true;
            _animator.SetBool("IsJumping", false);
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            _isGrounded = false;
        }
    }
}
