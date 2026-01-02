using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PositionUtils
{
    public static bool IsPositionInsideFieldOfSight(in Vector3 targetPosition, in Transform referenceTransform, float sightZoneRadius, float sightZoneAngle)
    {
        if (Vector3.Distance(targetPosition, referenceTransform.position) >= sightZoneRadius) return false;
        float playerAngleFromEnemy = Vector3.Angle(referenceTransform.forward, TargetDirectionFromReference(targetPosition, referenceTransform.position));
        return playerAngleFromEnemy < sightZoneAngle / 2;
    }

    public static Vector3 TargetDirectionFromReference(Vector3 targetPosition, Vector3 referencePosition)
    {
        return (targetPosition - referencePosition).normalized;
    }
}
