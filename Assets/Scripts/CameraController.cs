using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


public class CameraController : MonoBehaviour
{
   // Reference to the player GameObject.
   public Transform trackedObject;

   // The distance between the camera and the player.

   public Vector3 offset = new Vector3(0.0f, 15f, -0.3f);

   public float minDistance = 3;
   public float maxDistance = 10;
   public float moveSpeed = 20;
   public float updateSpeed = 10;
   
   public float heightOfThePlayer = 6;

 //  [Range(0,10)]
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
      //ahead.transform.position = trackedObject.position;  //+ trackedObject.forward * (maxDistance * 0.25f);
  	   
      
      //currentDistance += Input.GetAxisRaw(moveAxis) * moveSpeed * Time.deltaTime;
     	
      //currentDistance = Mathf.Clamp(currentDistance, minDistance, maxDistance);
      
         	//transform.position = Vector3.MoveTowards(transform.position, trackedObject.position  + Vector3.up * currentDistance - trackedObject.forward * (currentDistance + maxDistance * 0.5f) , updateSpeed * Time.deltaTime);
   

      Vector3 camPosXZ = new Vector3(transform.position.x, 0f, transform.position.z);
      //Vector3 trackedObjPosXZ = new Vector3(trackedObject.position.x, 0f, trackedObject.position.z);

      Vector3 trackedObjPosSameHeightAsCam = new Vector3(trackedObject.position.x, transform.position.y, trackedObject.position.z);

      currentDistance = Vector3.Distance(transform.position, trackedObjPosSameHeightAsCam);

 

      if(currentDistance > maxDistance){
         transform.position = Vector3.MoveTowards(transform.position, trackedObjPosSameHeightAsCam, updateSpeed * Time.deltaTime);   
      }
      else if(currentDistance < minDistance)
      {  
         //Recup position relative opposee du target a la cam puis translation en position monde pour que la cam s'eloigne
         //de l'objet target 
         Vector3 trackedObjPosRelToCam = trackedObjPosSameHeightAsCam - transform.position;
         Vector3 trackedObjGlobWorldPosOppositeToCam = transform.position - trackedObjPosRelToCam; 
         transform.position = Vector3.MoveTowards(transform.position, trackedObjGlobWorldPosOppositeToCam, updateSpeed * Time.deltaTime);
      }

     /* if(heightOfThePlayer > transform.position.y - trackedObject.transform.position.z)
      {
         transform.position = Vector3.MoveTowards(transform.position, transform.position + Vector3.up,  updateSpeed * Time.deltaTime );
      }*/

      transform.LookAt(trackedObject.position);
   	
      _renderer.enabled = (currentDistance > hideDistance);
   } 
}