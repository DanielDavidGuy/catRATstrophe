using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
	public static PlayerMovement instance;
	[SerializeField] private float acceleration, maxSpeed, friction;
	[SerializeField] private AudioClip walkSound;
	private float moveSpeed = 0;
	[SerializeField] private float terminalVelocity;
	private Rigidbody2D rigidBody;
	private PlayerInput input;
	private InputAction moveAction;
	private Vector2 moveDirection;
	public Vector2 currentDirection;
	private AudioSource audioSource;
	private bool isMoving;
	private float stepTimer;

	void Awake()
	{
		rigidBody = GetComponent<Rigidbody2D>();
		audioSource = GetComponent<AudioSource>();
		input = new PlayerInput();
		moveAction = input.Player.Move;
		if (PlayerMovement.instance == null) PlayerMovement.instance = this;
	}

	void OnEnable() { input.Player.Enable(); }

	void OnDisable() { input.Player.Disable(); }

	protected void Move()
	{
		if (moveDirection.magnitude > 0)
		{
			if (moveSpeed < terminalVelocity) moveSpeed += acceleration;
			rigidBody.linearVelocity = moveDirection * moveSpeed;
			isMoving = true;
		} else {
			if (moveSpeed >= 0) moveSpeed -= friction;
			rigidBody.linearVelocity = rigidBody.linearVelocity.normalized * moveSpeed;
			isMoving = false;
		}
		UpdateCurrentRotation();
	}

	protected void UpdateCurrentRotation()
	{
        if (moveDirection == Vector2.zero) return;
        currentDirection = moveDirection;
		transform.eulerAngles = new Vector3(0, 0, -90 + Mathf.Atan2(moveDirection.y, moveDirection.x) * 180 / Mathf.PI);
	}
	void Update()
	{
		moveDirection = moveAction.ReadValue<Vector2>().normalized;
	}

	void FixedUpdate()
	{
		Move();
		checkForSound();
	}

	private void checkForSound()
	{
		if (isMoving)
        {
            stepTimer -= Time.deltaTime;
            if (stepTimer <= 0f)
            {
        	AudioHelper.PlaySoundWithRandomizedPitch(audioSource, walkSound, 0.7f, 0.9f);
                stepTimer = 0.3f;
            }
        }
        else
        {
            stepTimer = 0.1f;
        }
	}

	public void scaleSpeed(float scale)
	{
		terminalVelocity = maxSpeed * scale;
	}
}
