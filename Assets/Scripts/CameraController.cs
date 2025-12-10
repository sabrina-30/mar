using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
   // Reference to the player GameObject.
   public Transform trackedObject;

   // The distance between the camera and the player.

   public Vector3 offset = new Vector3(0.0f, 15f, -0.3f);

   public float maxDistance = 10;
   public float moveSpeed = 20;
   public float updateSpeed = 10;
   
   [Range(0,10)]
   public float currentDistance = 5;

   private string moveAxis = "Mouse ScrollWheel";
   private GameObject ahead;
   private MeshRenderer _renderer;
   public float hideDistance = 1.5f;


   // Start is called before the first frame update.
   void Start() {
      ahead = new GameObject("ahead");
    	_renderer = trackedObject.gameObject.GetComponent<MeshRenderer>();
   }

   // LateUpdate is called once per frame after all Update functions have been completed.
   void LateUpdate() {
      // Maintain the same offset between the camera and player throughout the game.
      //transform.position = player.transform.position + offset; 
   
      //Comprendre ce code et refaire les calculs

      ahead.transform.position = trackedObject.position;  //+ trackedObject.forward * (maxDistance * 0.25f);
  	   currentDistance += Input.GetAxisRaw(moveAxis) * moveSpeed * Time.deltaTime;
     	currentDistance = Mathf.Clamp(currentDistance, 0, maxDistance);
    	transform.position = Vector3.MoveTowards(transform.position, trackedObject.position /* + Vector3.up * currentDistance - trackedObject.forward*/ * (currentDistance + maxDistance * 0.5f) , updateSpeed * Time.deltaTime);
    	transform.LookAt(ahead.transform);
   	_renderer.enabled = (currentDistance > hideDistance);
   } 
}