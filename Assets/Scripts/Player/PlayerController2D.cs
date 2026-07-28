using UnityEngine;
using ShadowEscape.Core;

namespace ShadowEscape.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(BoxCollider2D))]
    public class PlayerController2D : MonoBehaviour
    {
        [Header("Movement Settings")]
        public float walkSpeed = 5f;
        public float runSpeed = 8f;
        public float crouchSpeed = 2.5f;
        public float jumpForce = 12f;
        public float rollForce = 15f;
        
        [Header("Jump Settings")]
        public Transform groundCheck;
        public LayerMask groundLayer;
        public float groundCheckRadius = 0.2f;
        public int maxJumps = 2; // For double jump

        [Header("Wall Jump & Slide Settings")]
        public Transform wallCheck;
        public float wallCheckDistance = 0.5f;
        public float wallSlideSpeed = 2f;
        public Vector2 wallJumpForce = new Vector2(10f, 15f);

        private Rigidbody2D _rb;
        private int _jumpsRemaining;
        private bool _isGrounded;
        private bool _isTouchingWall;
        private bool _isWallSliding;
        private bool _isFacingRight = true;
        private bool _isRolling = false;
        private bool _isCrouching = false;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        private void Update()
        {
            if (GameManager.Instance.CurrentState != GameState.Playing) return;

            CheckEnvironment();
            HandleJump();
            HandleWallSlide();
            HandleRoll();
            HandleCrouch();
        }

        private void FixedUpdate()
        {
            if (GameManager.Instance.CurrentState != GameState.Playing)
            {
                _rb.velocity = Vector2.zero;
                return;
            }

            if (!_isRolling)
            {
                HandleMovement();
            }
        }

        private void CheckEnvironment()
        {
            _isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
            if (_isGrounded && _rb.velocity.y <= 0f)
            {
                _jumpsRemaining = maxJumps;
            }

            _isTouchingWall = Physics2D.Raycast(wallCheck.position, transform.right, wallCheckDistance, groundLayer);
        }

        private void HandleMovement()
        {
            float moveInput = InputManager.Instance.MovementInput.x;
            float currentSpeed = walkSpeed;

            if (_isCrouching) currentSpeed = crouchSpeed;
            else if (InputManager.Instance.RunHeld) currentSpeed = runSpeed;

            _rb.velocity = new Vector2(moveInput * currentSpeed, _rb.velocity.y);

            // Flip sprite
            if (moveInput > 0 && !_isFacingRight) Flip();
            else if (moveInput < 0 && _isFacingRight) Flip();
        }

        private void HandleJump()
        {
            if (InputManager.Instance.JumpPressed)
            {
                if (_isWallSliding)
                {
                    // Wall Jump
                    float jumpDir = _isFacingRight ? -1 : 1;
                    _rb.velocity = new Vector2(jumpDir * wallJumpForce.x, wallJumpForce.y);
                    Flip();
                }
                else if (_jumpsRemaining > 0)
                {
                    _rb.velocity = new Vector2(_rb.velocity.x, jumpForce);
                    _jumpsRemaining--;
                }
            }
        }

        private void HandleWallSlide()
        {
            if (_isTouchingWall && !_isGrounded && _rb.velocity.y < 0)
            {
                _isWallSliding = true;
                _rb.velocity = new Vector2(_rb.velocity.x, Mathf.Clamp(_rb.velocity.y, -wallSlideSpeed, float.MaxValue));
            }
            else
            {
                _isWallSliding = false;
            }
        }

        private void HandleRoll()
        {
            if (InputManager.Instance.RollPressed && _isGrounded && !_isRolling)
            {
                StartCoroutine(RollRoutine());
            }
        }

        private System.Collections.IEnumerator RollRoutine()
        {
            _isRolling = true;
            float rollDir = _isFacingRight ? 1f : -1f;
            _rb.velocity = new Vector2(rollDir * rollForce, _rb.velocity.y);
            
            // Wait for roll duration (approximate with a delay)
            yield return new WaitForSeconds(0.4f);
            
            _isRolling = false;
        }

        private void HandleCrouch()
        {
            _isCrouching = InputManager.Instance.CrouchHeld && _isGrounded;
            // Additional logic for shrinking collider could go here.
        }

        private void Flip()
        {
            _isFacingRight = !_isFacingRight;
            transform.Rotate(0f, 180f, 0f);
        }

        private void OnDrawGizmosSelected()
        {
            if (groundCheck != null)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
            }

            if (wallCheck != null)
            {
                Gizmos.color = Color.blue;
                Gizmos.DrawLine(wallCheck.position, wallCheck.position + transform.right * wallCheckDistance);
            }
        }
    }
}
