using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class GizmoDrawer : MonoBehaviour
{

    private float attackZoneHorizontalRadius;

    private float sightZoneRadius;

    private float sightZoneAngle;

    // Start is called before the first frame update
    void Start()
    {
        Animator animator = GetComponent<Animator>();
        sightZoneAngle = animator.GetParameter(0).defaultInt;


    }

    void OnDrawGizmosSelected()
    {
        GizmoShapesUtility.DrawWireDisk(transform.position, attackZoneHorizontalRadius, Color.red);
        GizmoShapesUtility.DrawWireDisk(transform.position, sightZoneRadius, Color.green);
        if (Application.isPlaying)
        {
            GizmoShapesUtility.DrawWireFieldOfSight(transform, sightZoneRadius, sightZoneAngle, Color.yellow);
        }
    }
}
