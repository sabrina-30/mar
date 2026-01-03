using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CamOneDirectionMode : MonoBehaviour
{
    [Range(2, 20)]
    public float smoothPositionBaseForce = 5f;

    [Range(2, 20)]
    public float camDistRelToTrackedObjectSmoothPos;

    [Range(0, 20)]
    public float camHeightRelToTrackedObejctSmoothPos;


    
    private Vector3 trackedObjectSmoothPosition;


    public void InitMode(Transform trackedObject)
    {
        trackedObjectSmoothPosition = trackedObject.position;
        transform.rotation = Quaternion.Euler(new(20f, 0f, 0f));

    }

    public void CamUpdateOneDirectionMode(in Transform trackedObject)
    {
        UpdateTrackedObjectSmoothPosition(trackedObject);
        transform.position = trackedObjectSmoothPosition + new Vector3(0, camHeightRelToTrackedObejctSmoothPos, -camDistRelToTrackedObjectSmoothPos);
        UpdateCamRotation(trackedObject);
    }

    private void UpdateTrackedObjectSmoothPosition(in Transform trackedObject)
    {
        float trackedObjectDistToSmoothPos = Vector3.Distance(trackedObjectSmoothPosition, trackedObject.position);
        trackedObjectSmoothPosition = Vector3.MoveTowards(trackedObjectSmoothPosition, trackedObject.position, smoothPositionBaseForce * trackedObjectDistToSmoothPos * Time.deltaTime);
    }


    private void UpdateCamRotation(in Transform trackedObject)
    {
        Vector3 smoothPosSameXposAsCam = new(transform.position.x, trackedObjectSmoothPosition.y, trackedObjectSmoothPosition.z);
        transform.LookAt(smoothPosSameXposAsCam);
    }

}
