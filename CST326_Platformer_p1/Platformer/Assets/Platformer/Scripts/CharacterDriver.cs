using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterDriver : MonoBehaviour
{
    private CharacterController _controller;
    
    public float groundAcceleration = 1f;
    public float walkSpeed= 1f;
    public float runSpeed =5f;

    public float apexHeight = 4.5f;
    public float apexTime = 0.5f;
    private bool returnToStart = false;
    [SerializeField] private Transform goalPole;
    public float airAcceleration = 0.5f;
    float _xVelocity;
    float _yVelocity;
    Quaternion _facingRight;
    Quaternion _facingLeft;
    Animator _animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _facingRight = Quaternion.Euler(0f, 90f, 0f);
        _facingLeft = Quaternion.Euler(0f, 260f, 0f);
        _controller = GetComponent<CharacterController>();
        _animator = GetComponent<Animator>();
        
    }

    private void Start()
    {
        GoalPoleLogic.finishedLevel +=GoalPoleLogicOnfinishedLevel;
    }

    

    private void GoalPoleLogicOnfinishedLevel(object sender, EventArgs e)
    {
        goalPole.position = new Vector3(223f, 8.33f, 0f);
        returnToStart= true;
        
    }

    // Update is called once per frame
    void Update()
    {
        
        // Poll Input
        float direction = 0f;
        if (Keyboard.current.aKey.isPressed) direction -= 1f;
        if (Keyboard.current.dKey.isPressed) direction += 1f;
        bool jumpPressedThisFrame = Keyboard.current.spaceKey.wasPressedThisFrame;
        bool jumpHeld = Keyboard.current.spaceKey.isPressed;
        bool runHeld = Keyboard.current.leftShiftKey.isPressed;
        if (_controller.isGrounded) // Ground-based movement
        {
            if (direction != 0f)
            {
                _xVelocity += direction * groundAcceleration * Time.deltaTime;
                transform.rotation = (direction > 0f) ? _facingRight: _facingLeft;
            }
            else
                _xVelocity = Mathf.MoveTowards(_xVelocity, 0f, groundAcceleration *
                                                               Time.deltaTime);
            if (jumpPressedThisFrame)
            {
                float jumpImpulse = 2f * apexHeight / apexTime;
                _yVelocity = jumpImpulse;
            }
            else if (_yVelocity < 0f)
                _yVelocity = -1f; // Keep it sticky (i.e. stay grounded)
        }
        else // Air-based movement
        {
            transform.rotation = (direction > 0f) ? _facingRight: _facingLeft;
            float gravity = -2f * apexHeight / (apexTime * apexTime);
            if (!jumpHeld)
                gravity *= 2f;
            _yVelocity += gravity * Time.deltaTime;
            _xVelocity += direction * airAcceleration * Time.deltaTime;
        }
// Speed Clamping
        float xMaxSpeed = runHeld ? runSpeed: walkSpeed;
        _xVelocity = Mathf.Clamp(_xVelocity, -xMaxSpeed, xMaxSpeed);
// Apply velocity to change position
        Vector3 deltaPosition = new Vector3(_xVelocity, _yVelocity, 0f) *
                                Time.deltaTime;
        CollisionFlags collisionFlags = _controller.Move(deltaPosition);
// Reset velocities based on collisions
        if ((collisionFlags & CollisionFlags.Above) != 0 && _yVelocity > 0f)
            _yVelocity = 0f;
        if ((collisionFlags & CollisionFlags.Sides) != 0)
            _xVelocity = 0f;
        
        _animator.SetFloat("Speed", Mathf.Abs(_xVelocity));
        _animator.SetBool("Grounded", _controller.isGrounded);
        
        if (returnToStart)
        {
            gameObject.transform.position = new Vector3(11f, 5f, 0f);
            returnToStart = false;
        }
        
        
        //Debug.Log($"Grounded: {_controller.isGrounded}");
    }
}
