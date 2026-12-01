using System;
//using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovementScript : MonoBehaviour
{
    //Components
    private CharacterController _controller;

    [Header("Inputs")]
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private InputActionReference slideAction;

    //States
    private enum PlayerState {IDLE, RUN, SLIDE, SLIDEWALK, DASH};
    private PlayerState _currentState = PlayerState.IDLE;

    //Player Ingame Stats
    private float _speed;
    private bool _isJumping;
    private bool _canMove = true;
    private float _playerHeight = 2.0f;
    private float _playerSlideHeight = 0.0f;
    private float _currSlideSpeed = 0.0f;

    private float _verticalVelocity;
    private bool _isGrounded;
    
    //Coyote timer variables
    private float _coyoteTimer;

    //Player Inputs
    private Vector3 _inputDirection;
    private Vector2 _moveInput;
    private bool _slideInput;

    [Header("Player Base Stats")]
    public float playerHealth = 100f;
    public float playerSpeed = 10f;
    public float playerCrouchSpeed = 5f;
    public float playerSlideSpeed = 20f;
    public float playerRotationSpeed = 1.0f;
    private float playerSlideTime = 0f;
    private float currPlayerSlideTime;


    public float playerJumpForce = 9f;
    public float playerFastFall = -20f;
    public float playerGravity = -12f;
    public float initialFallVelocity = -3f;
    public float coyoteTime = 0.3f;

    public float acceleration = 7.0f;

    public AudioSource walking;
    


    private void OnEnable()
    {
        jumpAction.action.performed += OnJumpPressed;
        jumpAction.action.canceled += OnJumpPressed;
        slideAction.action.performed += OnSlidePressed;
        slideAction.action.canceled += OnSlidePressed;
    }

    private void OnDisable()
    {
        jumpAction.action.performed -= OnJumpPressed;
        jumpAction.action.canceled -= OnJumpPressed;
        slideAction.action.performed -= OnSlidePressed;
        slideAction.action.canceled -= OnSlidePressed;
    }


    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _coyoteTimer = coyoteTime;
    }

    private void FixedUpdate()
    {

        //Debug.Log(_currentState);

        //Ground Check
        _isGrounded = _controller.isGrounded;

        //Allow player the ability to jump a little bit after falling off a ledge
        if(_coyoteTimer > 0)
        {
            _coyoteTimer -= Time.deltaTime; 
        }
        if(_isGrounded)
        {
            _coyoteTimer = coyoteTime;
        }

        ApplyGravity();

        if(_canMove)
        {
            _inputDirection = (transform.right * _moveInput.x + transform.forward * _moveInput.y).normalized;
        }
        else
        {
            //TODO: Add slight movement in a direction while sliding
        }

        float targetSpeed = playerSpeed;
        float currentHorizontalSpeed = new Vector3(_controller.velocity.x, 0.0f, _controller.velocity.z).magnitude;
        float speedOffset = 0.1f;

        if(_currentState == PlayerState.RUN && !walking.isPlaying)
        {
            walking.Play();
        }
        else if (_currentState != PlayerState.RUN || !_isGrounded)
        {
            walking.Stop();
        }

        //Player State Machine
        switch (_currentState)
        {
            case PlayerState.IDLE:

                targetSpeed = 0.0f;

                //Switch to RUN state
                if (_moveInput != Vector2.zero)
                    _currentState = PlayerState.RUN;
                    
                //Switch to SLIDE state
                if (_slideInput == true)
                    _currentState = PlayerState.SLIDE;
                    //stopaudio

                break;
            case PlayerState.RUN:

                targetSpeed = playerSpeed;

                //Switch to IDLE state
                if (_moveInput == Vector2.zero)
                    _currentState = PlayerState.IDLE;

                //Switch to SLIDE state
                if (_slideInput == true)
                {
                    //Set the initial slide speed when switching to SLIDE state from RUN state
                    _currSlideSpeed = playerSlideSpeed;
                    _currentState = PlayerState.SLIDE;
                }

                break;
            case PlayerState.SLIDE:

                if(_currSlideSpeed > playerCrouchSpeed)
                {
                    //Lock player movement if they are moving
                    _canMove = false;
                    if (_isGrounded)
                    {
                        if(playerSlideTime < 5f)//Let player build up to triggering an increase to viewer retention
                        {
                            playerSlideTime += Time.deltaTime;
                        }
                        else
                        {
                            playerSlideTime = 0f;
                            GameController.instance.IncreaseViewerRetention(GameController.ViewerRetentionCategories.SHMOVEMENT, 0.05f);
                        }
                        //Decrease slide speed as slide is held down
                        if (_currSlideSpeed > 0.0f)
                        {
                            _currSlideSpeed -= Time.deltaTime * acceleration * 2;
                        }
                        targetSpeed = _currSlideSpeed;
                    }
                }
                else
                {
                    _canMove = true;
                    targetSpeed = playerCrouchSpeed;
                }

                //Allow player to fast fall with crouch
                if (!_isJumping && !_isGrounded)
                {
                    _verticalVelocity = playerFastFall;
                }

                //Shrink player capsule height
                _controller.height = _playerSlideHeight;



                //Switch to RUN state
                if (_slideInput == false)
                {
                    _canMove = true;
                    _controller.height = _playerHeight;

                    _currSlideSpeed = 0f;

                    _currentState = PlayerState.RUN;

                }
                break;
        }

        //Handle player acceleration 
        if (currentHorizontalSpeed < targetSpeed - speedOffset || currentHorizontalSpeed > targetSpeed + speedOffset)
        {
            _speed = Mathf.Lerp(currentHorizontalSpeed, targetSpeed, Time.deltaTime * acceleration);
        }
        else
        {   
            _speed = targetSpeed;       
        }

        Vector3 finalMove = _inputDirection * _speed;
        finalMove.y = _verticalVelocity;
        _controller.Move(finalMove * Time.deltaTime);
    }

    void ApplyGravity()
    {
        //Keep gravity to an initial value while grounded
        if (_isGrounded && _verticalVelocity < 0)
        {
            _verticalVelocity = initialFallVelocity;
        }

        //Exponentially increase gravity as you fall
        _verticalVelocity += 2 * playerGravity * Time.deltaTime;

    }

    //Retrieve move input
    void OnMove(InputValue movementValue)
    {
        
        _moveInput = movementValue.Get<Vector2>();
    }

    void OnSlidePressed(InputAction.CallbackContext slideValue)
    {
        if (slideValue.ReadValue<float>() == 0)
        {
            _slideInput = false;
        }
        else
        {
            _slideInput = true;
        }
    }

    //Retrieve jump input
    void OnJumpPressed(InputAction.CallbackContext jumpValue)
    {
        //Variable jump height
        if (jumpValue.ReadValue<float>() == 0)
        {
            //Cut jump velocity
            _isJumping = false;
            if (!_isGrounded && _verticalVelocity > 0)
            {
                _verticalVelocity = 0;
            }
        }
        else
        {
            _isJumping = true;
            //On Jump pressed
            if (_isGrounded || _coyoteTimer > 0)
            {   
                _verticalVelocity = playerJumpForce;   
            }
        }
        //Prevent double jump
        _coyoteTimer = 0;
    }
}
