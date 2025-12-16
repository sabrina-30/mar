using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;

[RequireComponent(typeof(Cam360Mode))]
[RequireComponent(typeof(CamOneDirectionMode))]
public class CameraController : MonoBehaviour
{
   // Reference to the player GameObject.
   public Transform trackedObject;

   private Cam360Mode Cam360ModeScriptPrivate;

   private CamOneDirectionMode CamOneDirectionScript;

   void Awake()
   {
      Cam360ModeScriptPrivate = GetComponent<Cam360Mode>();
      CamOneDirectionScript = GetComponent<CamOneDirectionMode>();
   }


   // Start is called before the first frame update.
   void Start()
   {
      //CamMode360ScriptPrivate.InitMode(trackedObject);
      CamOneDirectionScript.InitMode(trackedObject);
   }

   // LateUpdate is called once per frame after all Update functions have been completed.
   void LateUpdate()
   {
      //CamMode360ScriptPrivate.CamUpdate360Mode(in trackedObject);
      CamOneDirectionScript.CamUpdateOneDirectionMode(in trackedObject);
   }


}