using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;

[RequireComponent(typeof(Cam360Mode))]
public class CameraController : MonoBehaviour
{
   // Reference to the player GameObject.
   public Transform trackedObject;

   private Vector3 offset;

   private Cam360Mode CamMode360ScriptPrivate;

   void Awake()
   {
      CamMode360ScriptPrivate = GetComponent<Cam360Mode>();
   }


   // Start is called before the first frame update.
   void Start()
   {
      CamMode360ScriptPrivate.InitMode(trackedObject);

      offset = transform.position - trackedObject.position;
      
   }

   // LateUpdate is called once per frame after all Update functions have been completed.
   void LateUpdate()
   {
      // Maintain the same offset between the camera and player throughout the game.
      //transform.position = player.transform.position + offset; 

      //Comprendre ce code et refaire les calculs
      //ahead.transform.position = trackedObject.position;  //+ trackedObject.forward * (maxDistance * 0.25f);

      CamMode360ScriptPrivate.CamUpdate360Mode(in trackedObject);

   }

   private void CamUpdateStaticMode()
   {
      transform.position = trackedObject.position + offset;
   }
}