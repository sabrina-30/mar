using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
       // Rigidbody of the player.
       private Rigidbody rigidBody;

       // UI text component to display count of "PickUp" objects collected.
       public TextMeshProUGUI countText;

       // UI object to display winning text.
       public GameObject winTextObject;

       public Transform cameraTransform;

       private InputAction jumpAction;
       private InputAction attackAction;

       // Variable to keep track of collected "PickUp" objects.
       private int count;

       // Movement along X and Y axes.
       private float movementX;
       private float movementY;

       // Valeurs de configurations

       public float baseAirSpeedForce = 10f;
       public float basePlayerSpeedForce = 20f;
       public float speedForceWithSpeedPowerUp = 35f;
       public int speedPowerDuration = 250;     // 5 secondes ( 50 * 5 avec 50 = nb frames /s)


       // Peut changer en fonction de l'etat du perso (power-ups notamment)
       private float currentSpeedForce = 20f;
       public float jumpForce = 1000f;
       private int speedPowerTimeRemaining = 0;  // 0 implique power up inactif

       // Variables de changement de dimensions
       private Vector3 scaleChanging = new Vector3(0.2f, 0.2f, 0.2f);
       private Vector3 vectorScaleMax = new Vector3(2f, 2f, 2f);
       private Vector3 vectorScaleMin = new Vector3(1f, 1f, 1f);
       private bool isSizeIncreasing = false;

       private bool onGround = false;


       private RaycastHit groundRaycastHit = new();


       // Start is called before the first frame update.
       void Start()
       {
              // Get and store the Rigidbody component attached to the player.
              rigidBody = GetComponent<Rigidbody>();

              // Initialize count to zero.
              count = 0;

              // Update the count display.
              SetCountText();

              // Initially set the win text to be inactive.
              winTextObject.SetActive(false);

              jumpAction = InputSystem.actions.FindAction("Jump");
              attackAction = InputSystem.actions.FindAction("Attack");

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
              if (attackAction.WasPressedThisFrame() && transform.localScale.x == 1.0f)
              {
                     isSizeIncreasing = true;
              }
              HandleJump();
       }


       private Vector3 ApplyCamYRotation(Vector3 vector)
       {
              Vector3 eulerRotations = cameraTransform.rotation.eulerAngles;
              Vector3 eulerY = new(0f, eulerRotations.y, 0f);
              return Quaternion.Euler(eulerY) * vector;
       }

       // FixedUpdate is called once per fixed frame-rate frame.
       private void FixedUpdate()
       {
               GroundCheck();

              // Create a 3D movement vector using the X and Y inputs.
              Vector3 movement = new(movementX, 0.0f, movementY);
              movement = ApplyCamYRotation(movement);

              // Apply force to the Rigidbody to move the player.
              handleSpeedPowerUp();


              if(onGround){
                     rigidBody.AddForce(movement * currentSpeedForce);
              }
              else
              {
                     rigidBody.AddForce(movement * baseAirSpeedForce);
              }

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

       private void activateSpeedPowerUp()
       {
              speedPowerTimeRemaining = speedPowerDuration;
              currentSpeedForce = speedForceWithSpeedPowerUp;
       }

       private void handleSpeedPowerUp()
       {
              if (speedPowerTimeRemaining > 0)
              {
                     speedPowerTimeRemaining--;
              }
              else
              {
                     currentSpeedForce = basePlayerSpeedForce;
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
                     activateSpeedPowerUp();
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
              countText.text = "Count: " + count.ToString();

              // Check if the count has reached or exceeded the win condition.
              if (count >= 9)
              {
                     // Display the win text.
                     winTextObject.SetActive(true);

                     // Destroy the enemy GameObject.
                     Destroy(GameObject.FindGameObjectWithTag("Enemy"));
              }
       }

       private void OnCollisionEnter(Collision collision)
       {
              if (collision.gameObject.CompareTag("Enemy"))
              {
                     // Destroy the current object
                     Destroy(gameObject);

                     // Update the winText to display "You Lose!"
                     winTextObject.gameObject.SetActive(true);
                     winTextObject.GetComponent<TextMeshProUGUI>().text = "You Lose!";

              }
              //onGround = true;
       }


       // private void OnCollisionStay(Collision collisionInfo) {

       //}

       /* void OnCollisionExit(Collision other){
               onGround= false;
        }
   */


       void GroundCheck()
       {
              onGround = Physics.SphereCast(transform.position, 0.45f, Vector3.down, out groundRaycastHit, 0.13f);
              Debug.DrawRay(transform.position, Vector3.down * 10);
       }

       void OnDrawGizmos()
       {
              Gizmos.color = Color.red;
              Gizmos.DrawSphere(transform.position + (Vector3.down * 0.13f), 0.45f);
       }
       private void HandleJump()
       {

              if (jumpAction.WasPressedThisFrame() && onGround)
              { // Ajouter verif si au sol
                     Vector3 jumpForceVector = new(0.0f, jumpForce, 0.0f);
                     rigidBody.AddForce(jumpForceVector);
              }
       }
}