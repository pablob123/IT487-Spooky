
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float currentMoveSpeed;
    public float moveSpeed = 5f;
    public float sneakMoveSpeed = 3f;

    Rigidbody2D rb;
    Vector2 currentInput;
    public Vector2 lastMoveDirection = Vector2.down;
    public bool isMovementLocked = false;
    public bool isHidden = false;

    public bool isSneaking => Input.GetKey(KeyCode.LeftShift)
                          && !isMovementLocked
                          && !isAutoWalking
                          && !InventoryToggle.IsOpen;

    public bool isMoving => currentInput != Vector2.zero;

    public bool isAutoWalking = false;
    public Transform autoWalkTarget;
    public float autoWalkSpeed = 2f;

    [SerializeField] private Interactor interactor;

    public AudioSource footsteps;
    public AudioClip normalWalking;
    public AudioClip dirtWalking;
    public bool onDirt = false;
    private Animator _animator;
    private bool faceRight = false;

    public EnemyAI outsideMonster;
    public HouseMonsterAI houseMonster;



    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();

        currentMoveSpeed = moveSpeed;

        footsteps.clip = normalWalking;
        footsteps.loop = true;
        footsteps.playOnAwake = false;

        footsteps.Play();
        footsteps.Pause();
    }

    void Update()
    {
        if (PauseMenu.IsPaused)
            return;
        outsideMonster = FindAnyObjectByType<EnemyAI>(FindObjectsInactive.Include);
        houseMonster = FindAnyObjectByType<HouseMonsterAI>(FindObjectsInactive.Include); //I know this is bad practice I dont what else to do though - Justice
        if (isAutoWalking)
        {
            Vector2 direction = (Vector2)autoWalkTarget.position - rb.position;

            if (direction.magnitude > 0.1f)
            {
                currentInput = direction.normalized;
                rb.linearVelocity = currentInput * autoWalkSpeed;
            }
            else
            {
                isAutoWalking = false;
                currentInput = Vector2.zero;
                rb.linearVelocity = Vector2.zero;
            }
            playerAnim(currentInput);
        }

        else if (!isMovementLocked && !InventoryToggle.IsOpen)
        {
            currentInput = GetInput();
            rb.linearVelocity = currentInput * currentMoveSpeed;
            if (isSneaking)
            {
                if(outsideMonster != null)
                {
                    outsideMonster.currentDetectionRange = outsideMonster.sneakDetectionRange;
                }
                if(houseMonster != null)
                {
                    houseMonster.currentDetectionRange = houseMonster.sneakDetectionRange;
                }
                currentMoveSpeed = sneakMoveSpeed;
            }
            else{
                if(outsideMonster != null)
                {
                    outsideMonster.currentDetectionRange = outsideMonster.detectionRange;
                }
                if(houseMonster != null)
                {
                    houseMonster.currentDetectionRange = houseMonster.detectionRange;
                }
                currentMoveSpeed = moveSpeed;
            }
            playerAnim(currentInput);
            
        }
        else
        {
            currentInput = Vector2.zero;
            rb.linearVelocity = Vector2.zero;
            playerAnim(currentInput);
        }

        if (currentInput != Vector2.zero)
        {
            lastMoveDirection = currentInput.normalized;
            interactor.SetFacingDirection(lastMoveDirection);
        }

        AudioClip walkingSound = onDirt ? dirtWalking : normalWalking;
        footsteps.volume = 1f;

        if (footsteps.clip != walkingSound)
        {
            footsteps.Stop();
            footsteps.clip = walkingSound;

            footsteps.Play();
            footsteps.Pause();
        }

        if (currentInput != Vector2.zero)
        {
            if (!footsteps.isPlaying)
                footsteps.UnPause();
        }
        else
        {
            footsteps.Pause();
        }
    }
    private void playerAnim(Vector2 moveDirection)
    {
        if (currentInput.x > 0)
        {
            faceRight = true;
            _animator.Play("PlayerWalkRight");
        }

        else if (currentInput.x < 0)
        {
            faceRight = false;
            _animator.Play("PlayerWalkLeft");
        }

        else if (currentInput.y != 0 && currentInput.x == 0)
        {
            if (faceRight == false)
            {
                _animator.Play("PlayerWalkLeft");
            }
            else if (faceRight == true)
            {
                _animator.Play("PlayerWalkRight");
            }
        }

        else if (currentInput.x == 0 && faceRight == true)
        {
            _animator.Play("PlayerIdleRight");
        }

        else if (currentInput.x == 0 && faceRight == false)
        {
            _animator.Play("PlayerIdleLeft");
        }
    }

    void FixedUpdate()
    {
    }

    Vector2 GetInput()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        return new Vector2(moveX, moveY);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Dirt"))
            onDirt = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Dirt"))
            onDirt = false;
    }
}
