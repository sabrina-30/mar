using UnityEngine;


[RequireComponent(typeof(Cam360Mode))]
[RequireComponent(typeof(CamOneDirectionMode))]
public class CameraController : MonoBehaviour
{

   public enum CameraMode
   {
      CAM_MODE_360,
      CAM_MODE_ONE_DIRECTION
   }


   public CameraMode cameraMode = CameraMode.CAM_MODE_ONE_DIRECTION;

   public Transform trackedObject;

   private Cam360Mode Cam360ModeScript;

   private CamOneDirectionMode CamOneDirectionScript;

   void Awake()
   {
      Cam360ModeScript = GetComponent<Cam360Mode>();
      CamOneDirectionScript = GetComponent<CamOneDirectionMode>();
   }


   // Start is called before the first frame update.
   void Start()
   {

      switch (cameraMode)
      {
         case CameraMode.CAM_MODE_360: Cam360ModeScript.InitMode(trackedObject); break;
         case CameraMode.CAM_MODE_ONE_DIRECTION: CamOneDirectionScript.InitMode(trackedObject); break;
      }
   }

   // LateUpdate is called once per frame after all Update functions have been completed.
   void LateUpdate()
   {
      if (trackedObject)
      {
         switch (cameraMode)
         {
            case CameraMode.CAM_MODE_360: Cam360ModeScript.CamUpdate360Mode(in trackedObject); break;
            case CameraMode.CAM_MODE_ONE_DIRECTION: CamOneDirectionScript.CamUpdateOneDirectionMode(in trackedObject); break;
         }
      }
   }

}