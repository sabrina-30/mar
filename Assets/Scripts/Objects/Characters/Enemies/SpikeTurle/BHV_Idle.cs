using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Diagnostics;
using UnityEngine.UIElements;


public class Idle : StateMachineBehaviour
{
    [Range(0, 20)]
    public float sightZoneRadius = 8f;

    [Range(0, 360)]
    public float sightZoneAngle = 90f;
    private GameObject player;

    private Transform transform;

    // OnStateEnter is called before OnStateEnter is called on any state inside this state machine
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        player = GameObject.FindGameObjectWithTag("Player");
        transform = animator.GetComponent<Transform>();
        animator.SetBool("PlayerInSightRange", false);
    }


    // OnStateUpdate is called before OnStateUpdate is called on any state inside this state machine
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (!player)
        {
            animator.SetBool("PlayerDied", true);
            return;
        }
        if (PositionUtils.IsPositionInsideFieldOfSight(player.transform.position, transform, sightZoneRadius, sightZoneAngle))
        {
            animator.SetBool("PlayerInSightRange", true);
        }
    }

    void OnDrawGizmosSelected()
    {
        GizmoShapesUtility.DrawWireDisk(transform.position, sightZoneRadius, Color.green);
        if (Application.isPlaying)
        {
            Gizmos.color = Color.green;

        //    Gizmos.DrawLine(transform.position, sightZoneLeftEdge);
         //   Gizmos.DrawLine(transform.position, sightZoneRightEdge);
        }
    }

    // OnStateExit is called before OnStateExit is called on any state inside this state machine
    //override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    
    //}

    // OnStateMove is called before OnStateMove is called on any state inside this state machine
    //override public void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    
    //}

    // OnStateIK is called before OnStateIK is called on any state inside this state machine
    //override public void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    
    //}

    // OnStateMachineEnter is called when entering a state machine via its Entry Node
    //override public void OnStateMachineEnter(Animator animator, int stateMachinePathHash)
    //{
    //    
    //}

    // OnStateMachineExit is called when exiting a state machine via its Exit Node
    //override public void OnStateMachineExit(Animator animator, int stateMachinePathHash)
    //{
    //    
    //}
}
