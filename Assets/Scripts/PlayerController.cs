using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
 // Rigidbody of the player.
 private Rigidbody rb; 

 public float basePlayerSpeed = 5f;
 
 private float speedUpPlayerSpeed = 8f;
 // Variable to keep track of collected "PickUp" objects.
 private int count;

 // Movement along X and Y axes.
 private float movementX;
 private float movementY;

 // Speed at which the player moves.
 public float speed = 0;


// Changing scale
 private Vector3 scaleChanging = new Vector3(0.2f, 0.2f, 0.2f);
 private Vector3 vecteurScaleMax = new Vector3(2f, 2f, 2f); 
 private Vector3 vecteurScaleMin = new Vector3(1f, 1f, 1f);

 private bool isSizeIncreasing = false; 
 
 // UI text component to display count of "PickUp" objects collected.
 public TextMeshProUGUI countText;

 // UI object to display winning text.
 public GameObject winTextObject;

 // Start is called before the first frame update.
 void Start()
    {
 // Get and store the Rigidbody component attached to the player.
        rb = GetComponent<Rigidbody>();

 // Initialize count to zero.
        count = 0;

 // Update the count display.
        SetCountText();

 // Initially set the win text to be inactive.
        winTextObject.SetActive(false);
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


       private void Update() {
              if (Keyboard.current.spaceKey.wasPressedThisFrame && transform.localScale.x == 1.0f)
              {
                     isSizeIncreasing = true;
              }
       }

 // FixedUpdate is called once per fixed frame-rate frame.
 private void FixedUpdate() 
    {
 // Create a 3D movement vector using the X and Y inputs.
        Vector3 movement = new Vector3 (movementX, 0.0f, movementY);

 // Apply force to the Rigidbody to move the player.
        rb.AddForce(movement * speed); 

        // Check if the spacebar is pressed
     

       if(isSizeIncreasing){
              if(transform.localScale.x >= vecteurScaleMax.x){
                     transform.localScale = vecteurScaleMax;
                     isSizeIncreasing = false;
              }
              else {
                     transform.localScale += scaleChanging;
              }
       }
       else {
              if(transform.localScale.x <= vecteurScaleMin.x){
                     transform.localScale = vecteurScaleMin;
              }
              else {
                     transform.localScale -= scaleChanging;
              }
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
            SetCountText();        }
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

}


}