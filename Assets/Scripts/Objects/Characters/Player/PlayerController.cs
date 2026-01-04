using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    private enum Weight
    {
        NORMAL,
        HEAVY
    }

    // Valeurs de configurations

    [Header("Heavy form attributes")]
    [SerializeField]
    private float heavyFormAirSpeedForce = 10f;
    [SerializeField]
    private float heavyFormAirDrag = 0.2f;
    [SerializeField]
    private float heavyFormGroundDrag = 1f;
    [SerializeField]
    private float heavyFormGroundSpeedForce = 20f;
    [SerializeField]
    private float heavyFormMass = 3f;

    [Header("Normal form attributes")]
    [SerializeField]
    private float normalFormAirSpeedForce = 10f;
    [SerializeField]
    private float normalFormAirDrag = 0.2f;
    [SerializeField]
    private float normalFormGroundDrag = 1f;
    [SerializeField]
    private float normalFormGroundSpeedForce = 20f;
    [SerializeField]
    private float normalFormMass = 1f;

    [Header("Global attributes")]
    [SerializeField]
    private float jumpForce = 1000f;

    [SerializeField]
    private float speedForceWithSpeedPowerUp = 35f;
    [SerializeField]
    private int speedPowerDuration = 250;     // 5 secondes ( 50 * 5 avec 50 = nb frames /s)


    [Header("Form change material set events")]
    [SerializeField]
    private UnityEvent MaterialSetNormalEvent = new();
    [SerializeField]
    private UnityEvent MaterialSetHeavyEvent = new();

    // Private non-serializable fields

    // Peut changer en fonction de l'etat du perso (power-ups notamment)
    private float currentSpeedForce = 0f;
    private int speedPowerTimeRemaining = 0;  // 0 implique power up inactif

    private Weight currWeight;

    private Transform cameraTransform;  // Used to change input direction from the camera's rotation

    // Variables de changement de dimensions
    private Vector3 scaleChanging = new(0.2f, 0.2f, 0.2f);
    private Vector3 vectorScaleMax = new(2f, 2f, 2f);
    private Vector3 vectorScaleMin = new(1f, 1f, 1f);
    private bool isSizeIncreasing = false;


    private bool onGround = false;
    private RaycastHit groundRaycastHit = new();



    private Rigidbody rigidBody; // Rigidbody of the player

    // User input actions
    private InputAction jumpAction;
    private InputAction attackAction;
    private InputAction debugToggleHeavyAction;


    // Use for debug
    private Vector3 movementRotatedWithNormalDebug;


    // Leftover from the roll-a-ball tutorial


    private int count;     // Variable to keep track of collected "PickUp" objects.

    // Movement along X and Y axes.
    private float movementX;
    private float movementY;


    // UI text component to display count of "PickUp" objects collected.
    //public TextMeshProUGUI countText;

    // UI object to display winning text.
    //public GameObject winTextObject;

// Actions
    public InputActionAsset actions;

    // Start is called before the first frame update.
    void Start()
    {
        cameraTransform = GameObject.FindGameObjectWithTag("MainCamera").transform;

        InitDebugVariables();

        // Get and store the Rigidbody component attached to the player.
        rigidBody = GetComponent<Rigidbody>();

        // Initialize count to zero.
        count = 0;

        // Update the count display.
        SetCountText();

        // Initially set the win text to be inactive.
        // winTextObject.SetActive(false);

        jumpAction = actions.FindActionMap("Player").FindAction("Jump");
        attackAction = actions.FindActionMap("Player").FindAction("Attack");
        debugToggleHeavyAction = actions.FindActionMap("Player").FindAction("DebugToggleHeavy");

        movementRotatedWithNormalDebug = transform.position;

        currWeight = Weight.NORMAL;
    }



    // This function is called when a move input is detected.
    void OnMove(InputValue movementValue)
    {
        // Convert the input value into a Vector2 for movement.
        Vector2 movementVector = movementValue.Get<Vector2>();

        // Store the X and Y components of the movement.
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    private void Update()
    {
        HandleJump();
        HandleGrowAttack();
        HandleDebugFeatures();
    }




    // FixedUpdate is called once per fixed frame-rate frame.
    private void FixedUpdate()
    {
        GroundCheck();
        UpdatePhysicsAttributes();

        UpdateSpeedPowerUp();
        UpdateHorizontalMovement();
        UpdateGrowAttack();

    }


    private Vector3 ApplyCamYRotation(Vector3 directionVector)
    {
        Vector3 eulerY = new(0f, cameraTransform.rotation.eulerAngles.y, 0f);
        return Quaternion.Euler(eulerY) * directionVector;
    }

    private Vector3 ApplyNormalRotation(Vector3 directionVector)
    {
        return Quaternion.FromToRotation(Vector3.up, groundRaycastHit.normal) * directionVector;
    }

    private void UpdateHorizontalMovement()
    {
        // Create a 3D movement vector using the X and Y inputs.
        Vector3 movement = new(movementX, 0.0f, movementY);
        movement = ApplyCamYRotation(movement);

        if (onGround)
        {
            //rotation du mouvement pour etre perpendiculaire a la surface
            movementRotatedWithNormalDebug = ApplyNormalRotation(movement);
            rigidBody.AddForce(movementRotatedWithNormalDebug * currentSpeedForce);
        }
        else
        {
            rigidBody.AddForce(movement * normalFormAirSpeedForce);
        }
    }


    private void UpdatePhysicsAttributes()
    {
        if (onGround)
        {
            rigidBody.drag = normalFormGroundDrag;
            currentSpeedForce = normalFormGroundSpeedForce;
        }
        else
        {
            rigidBody.drag = normalFormAirDrag;
            currentSpeedForce = normalFormAirSpeedForce;
        }
    }

    private void ActivateSpeedPowerUp()
    {
        speedPowerTimeRemaining = speedPowerDuration;
        currentSpeedForce = speedForceWithSpeedPowerUp;
    }

    private void UpdateSpeedPowerUp()
    {
        if (speedPowerTimeRemaining > 0)
        {
            speedPowerTimeRemaining--;
        }
        else
        {
            currentSpeedForce = normalFormGroundSpeedForce;
        }
    }

    void GroundCheck()
    {
        onGround = Physics.SphereCast(transform.position, 0.45f, Vector3.down, out groundRaycastHit, 0.13f);
        Debug.DrawRay(transform.position, Vector3.down * 10);
    }

    private void HandleJump()
    {
        if (jumpAction.WasPressedThisFrame() && onGround)
        {
            Vector3 jumpForceVector = new(0.0f, jumpForce, 0.0f);
            rigidBody.AddForce(ApplyNormalRotation(jumpForceVector));
        }
    }


    private void HandleGrowAttack()
    {
        if (attackAction.WasPressedThisFrame() && transform.localScale.x == 1.0f)
        {
            isSizeIncreasing = true;
        }
    }

    private void UpdateGrowAttack()
    {
        if (isSizeIncreasing)
        {
            if (transform.localScale.x >= vectorScaleMax.x)
            {
                transform.localScale = vectorScaleMax;
                isSizeIncreasing = false;
            }
            else
            {
                transform.localScale += scaleChanging;
            }
        }
        else
        {
            if (transform.localScale.x <= vectorScaleMin.x)
            {
                transform.localScale = vectorScaleMin;
            }
            else
            {
                transform.localScale -= scaleChanging;
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        if (onGround)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(transform.position + (Vector3.down * 0.13f), 0.45f);


            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, (movementRotatedWithNormalDebug * 5) + transform.position);
        }
    }

    private void InitDebugVariables()
    {
        movementRotatedWithNormalDebug = transform.position;
    }


    private void HandleDebugFeatures()
    {
        DebugHeavy();
    }

    private void DebugHeavy()
    {
        if (debugToggleHeavyAction.WasPressedThisFrame())
        {
            ToggleWeight();
        }
    }

    private void ToggleWeight()
    {
        if (currWeight == Weight.NORMAL)
        {
            Debug.Log("Set to heavy form");
            MaterialSetHeavyEvent?.Invoke();
            currWeight = Weight.HEAVY;
        }
        else
        {
            Debug.Log("Set to normal form");
            MaterialSetNormalEvent?.Invoke();
            currWeight = Weight.NORMAL;
        }
    }



    void OnTriggerExit(Collider other)
    {
        transform.localScale = new Vector3(1f, 1f, 1f);
    }


    // Function to update the displayed count of "PickUp" objects collected.
    void SetCountText()
    {
        // Update the count text with the current count.
        // countText.text = "Count: " + count.ToString();

        // Check if the count has reached or exceeded the win condition.
        if (count >= 9)
        {
            // Display the win text.
            //     winTextObject.SetActive(true);

            // Destroy the enemy GameObject.
            Destroy(GameObject.FindGameObjectWithTag("Enemy"));
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // Check if the object the player collided with has the "PickUp" tag.
        if (other.gameObject.CompareTag("PickUp"))
        {
            // Deactivate the collided object (making it disappear).
            other.gameObject.SetActive(false);

            // Increment the count of "PickUp" objects collected.
            count = count + 1;

            // Update the count display.
            SetCountText();
        }
        else if (other.gameObject.CompareTag("SpeedPickUp"))
        {
            other.gameObject.SetActive(false);
            ActivateSpeedPowerUp();
        }
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            // Destroy the current object
            Destroy(gameObject);

            // Update the winText to display "You Lose!"
            // winTextObject.gameObject.SetActive(true);
            // winTextObject.GetComponent<TextMeshProUGUI>().text = "You Lose!";

        }
        //onGround = true;
    }

}