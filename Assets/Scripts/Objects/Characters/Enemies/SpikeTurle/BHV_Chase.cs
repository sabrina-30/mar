using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class BHV_Chase : StateMachineBehaviour
{

    [Range(0, 20)]
    public float attackZoneHorizontalRadius = 4f; //Rayon dans lequel l'ennemi tentera une attaque aupres du joueur 

    private GameObject player;
    private NavMeshAgent navMeshAgent;

    public int chaseTimer = 30;



    private Transform transform;

    [Range(0, 20)]
    public float sightZoneRadius = 8f;

    [Range(0, 360)]
    public float sightZoneAngle = 90f;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        player = GameObject.FindGameObjectWithTag("Player");
        transform = animator.GetComponent<Transform>();
        navMeshAgent = animator.GetComponent<NavMeshAgent>();
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (!player)
        {
            animator.SetBool("PlayerDied", true);
            return;
        }

        if(!PositionUtils.IsPositionInsideFieldOfSight(player.transform.position, transform, sightZoneRadius, sightZoneAngle))
        {
            animator.SetBool("PlayerInSightRange", false);
        }

        navMeshAgent.SetDestination(player.transform.position);
        float horizontalDistanceToPlayer = Vector3.Distance(transform.position, player.transform.position);
        if (horizontalDistanceToPlayer < attackZoneHorizontalRadius)
        {
            animator.SetBool("PlayerInAttackRange", true);
        }
    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    //override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    
    //}

    // OnStateMove is called right after Animator.OnAnimatorMove()
    //override public void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that processes and affects root motion
    //}

    // OnStateIK is called right after Animator.OnAnimatorIK()
    //override public void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that sets up animation IK (inverse kinematics)
    //}
}
