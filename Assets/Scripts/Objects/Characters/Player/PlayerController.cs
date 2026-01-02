using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections.Generic;
using System;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{


    // Valeurs de configurations

    public float baseAirSpeedForce = 10f;
    public float baseAirDrag = 0.2f;

    public float baseGroundDrag = 1f;
    public float baseGroundSpeedForce = 20f;


    public float speedForceWithSpeedPowerUp = 35f;
    public int speedPowerDuration = 250;     // 5 secondes ( 50 * 5 avec 50 = nb frames /s)


    // Peut changer en fonction de l'etat du perso (power-ups notamment)
    private float currentSpeedForce = 0f;
    public float jumpForce = 1000f;
    private int speedPowerTimeRemaining = 0;  // 0 implique power up inactif

    // Variables de changement de dimensions
    private Vector3 scaleChanging = new(0.2f, 0.2f, 0.2f);
    private Vector3 vectorScaleMax = new(2f, 2f, 2f);
    private Vector3 vectorScaleMin = new(1f, 1f, 1f);
    private bool isSizeIncreasing = false;


    private bool onGround = false;
    private RaycastHit groundRaycastHit = new();

    private Vector3 movementRotatedWithNormalDebug;


    private enum Weight
    {
        NORMAL,
        HEAVY
    }

    private Weight weight;

    // Rigidbody of the player.
    private Rigidbody rigidBody;

    // UI text component to display count of "PickUp" objects collected.
    //public TextMeshProUGUI countText;

    // UI object to display winning text.
    //public GameObject winTextObject;

    private Transform cameraTransform;

    private InputAction jumpAction;
    private InputAction attackAction;
    private InputAction debugToggleHeavyAction;

    // Variable to keep track of collected "PickUp" objects.
    private int count;

    // Movement along X and Y axes.
    private float movementX;
    private float movementY;

    public Renderer bodyMeshRenderer;

    public Material materialBodyNormal;
    public Material materialBodyHeavy;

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

        jumpAction = InputSystem.actions.FindAction("Jump");
        attackAction = InputSystem.actions.FindAction("Attack");
        debugToggleHeavyAction = InputSystem.actions.FindAction("DebugToggleHeavy");

        movementRotatedWithNormalDebug = transform.position;

        weight = Weight.NORMAL;
        RetrieveBodyRendererFromCode();
    }


    //TODO: trouver un moyen de changer le materiaux de kirby en jeu
    private void RetrieveBodyRendererFromCode()
    {
        
        Renderer[] childrenRenderers = GetComponentsInChildren<Renderer>();

        // Cherche le MeshRenderer dont le nom de l'objet associe est "KirbyBody"
        for (int index = 0; index < childrenRenderers.Length; index++)
        {
            GameObject childObject = transform.GetChild(index).gameObject;
            if (childObject.name.StartsWith("KirbyBody"))
            {
                bodyMeshRenderer = childObject.GetComponent<Renderer>();
                Debug.Log("Kirby object for body found, name : " + bodyMeshRenderer.gameObject.name);
                return;
            }

        }
        Debug.LogError("Echec init obj Kirby : L'objet Kirby n'a pas d'objet enfant nomme 'KirbyBody'.");
        Destroy(this);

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
            rigidBody.AddForce(movement * baseAirSpeedForce);
        }
    }


    private void UpdatePhysicsAttributes()
    {
        if (onGround)
        {
            rigidBody.drag = baseGroundDrag;
            currentSpeedForce = baseGroundSpeedForce;
        }
        else
        {
            rigidBody.drag = baseAirDrag;
            currentSpeedForce = baseAirSpeedForce;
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
            currentSpeedForce = baseGroundSpeedForce;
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
            Debug.Log("DebugToggleHeavyAction pressed");
            ToggleWeight();
        }
    }

    private void ToggleWeight()
    {
        if (weight == Weight.NORMAL)
        {
            for(int i = 0; i < bodyMeshRenderer.materials.Length; i++)
            {
             bodyMeshRenderer.materials[i] = materialBodyHeavy;    
            }
            
            weight = Weight.HEAVY;
        }
        else
        {
            bodyMeshRenderer.materials[0] = materialBodyNormal;
            weight = Weight.NORMAL;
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