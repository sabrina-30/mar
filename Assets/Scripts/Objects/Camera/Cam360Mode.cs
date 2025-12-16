using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cam360Mode : MonoBehaviour
{
    // Start is called before the first frame update


    //Force pour que la position fluide suive la position cible
    [Range(2, 20)]
    public float smoothPositionBaseForce;

    [Range(2, 20)]
    public float baseMoveForce;

    [Range(2, 20)]
    public float minHorizontalDistFromTarget;

    [Range(2, 20)]
    public float maxHorizontalDistFromTarget;

    [Range(2, 20)]
    public float maxVerticalPosFromTarget;

    [Range(2, 20)]
    public float minVerticalPosFromTarget;

    private float currentDistance;
    private Vector3 trackedObjectSmoothPosition;


    public void InitMode(in Transform trackedObject)
    {
        trackedObjectSmoothPosition = trackedObject.position;
    }

    public void CamUpdate360Mode(in Transform trackedObject)
    {
        UpdateHorizontalTracking(trackedObject);
        UpdateVerticalTracking(trackedObject);
        UpdateTrackedObjectSmoothPosition(trackedObject);
        transform.LookAt(trackedObjectSmoothPosition);
    }

    private void UpdateHorizontalTracking(in Transform trackedObject)
    {
        Vector3 trackedObjPosSameHeightAsCam = new(trackedObject.position.x, transform.position.y, trackedObject.position.z);
        currentDistance = Vector3.Distance(transform.position, trackedObjPosSameHeightAsCam);

        if (currentDistance > maxHorizontalDistFromTarget)
        {
            float diffBetweenCurrDistAndMaxDist = MathF.Abs(maxHorizontalDistFromTarget - currentDistance);
            transform.position = Vector3.MoveTowards(transform.position, trackedObjPosSameHeightAsCam, baseMoveForce * diffBetweenCurrDistAndMaxDist * Time.deltaTime);
        }
        else if (currentDistance < minHorizontalDistFromTarget)
        {
            float diffBetweenCurrDistAndMinDist = MathF.Abs(minHorizontalDistFromTarget - currentDistance);
            transform.position = MoveAway(transform.position, trackedObjPosSameHeightAsCam, baseMoveForce * diffBetweenCurrDistAndMinDist * Time.deltaTime);
        }
    }


    private void UpdateVerticalTracking(in Transform trackedObject)
    {
        float camPosY = transform.position.y;
        float trackedObjectY = trackedObject.position.y;

        float currVerticalDistance = camPosY - trackedObjectY;

        if (maxVerticalPosFromTarget < currVerticalDistance)
        {
            float diffBetweenCurrYPosAndMaxYPos = MathF.Abs(maxVerticalPosFromTarget - currVerticalDistance);
            transform.position = Vector3.MoveTowards(transform.position, transform.position + Vector3.down, baseMoveForce * diffBetweenCurrYPosAndMaxYPos * Time.deltaTime);
        }
        else if (minVerticalPosFromTarget > currVerticalDistance)
        {
            float diffBetweenCurrYPosAndMinPos = MathF.Abs(minVerticalPosFromTarget - currVerticalDistance);
            transform.position = Vector3.MoveTowards(transform.position, transform.position + Vector3.up, baseMoveForce * diffBetweenCurrYPosAndMinPos * Time.deltaTime);
        }
    }


    private void UpdateTrackedObjectSmoothPosition(in Transform trackedObject)
    {
        float trackedObjectDistToSmoothPos = Vector3.Distance(trackedObjectSmoothPosition, trackedObject.position);
        trackedObjectSmoothPosition = Vector3.MoveTowards(trackedObjectSmoothPosition, trackedObject.position, smoothPositionBaseForce * trackedObjectDistToSmoothPos * Time.deltaTime);
    }


    private Vector3 MoveAway(Vector3 current, Vector3 target, float maxDistanceDelta)
    {
        Vector3 targetPosRelativeToCurrent = target - current;
        Vector3 worldTargetPosRelativelyOppositeToCurrent = current - targetPosRelativeToCurrent;
        return Vector3.MoveTowards(current, worldTargetPosRelativelyOppositeToCurrent, maxDistanceDelta);
    }

}
