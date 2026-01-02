using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Animator))]
public class Enemy0_movement : MonoBehaviour
{

   Animator animator;

   private enum States
   {
      STATE_IDLE,
      STATE_MOVE,
      STATE_CHASE,
      STATE_ATTACK,
      STATE_PLAYER_SPOTTED
   }

   [Range(0, 20)]
   public float attackZoneRadius = 4f; //Rayon dans lequel l'ennemi tentera une attaque aupres du joueur    

   [Range(0, 180)]
   public float attackZoneAngle = 30f;

   [Range(0, 20)]
   public float sightZoneRadius = 8f;

   [Range(0, 220)]
   public float sightZoneAngle = 90f;

   private readonly int playerSpottedReactionLength = 20;

   public float stopDistanceWhenPlayerLost = 1f;

   private readonly int attackLength = 50;

   // Reference to the player's transform.
   private GameObject player;

   // Reference to the NavMeshAgent component for pathfinding.
   private NavMeshAgent navMeshAgent;

   private States state = States.STATE_IDLE;



   private int stateCounter;

   // Start is called before the first frame update.
   void Start()
   {

      player = GameObject.FindGameObjectWithTag("Player");
      if (player == null)
      {
         Destroy(this); //Si pas de joueur a viser, destruction immediate
      }

      animator = GetComponent<Animator>();


      navMeshAgent = GetComponent<NavMeshAgent>();
   }


   // Update is called once per frame.
   void Update()
   {
      if (player == null) return;
      UpdateBehavior();
   }

   void FixedUpdate()
   {
      stateCounter++;
   }

   void SetState(States nextState)
   {
      state = nextState;
      stateCounter = 0;
   }

   private void UpdateBehavior()
   {
      switch (state)
      {
         case States.STATE_IDLE: Bhv_Idle(); return;
         case States.STATE_CHASE: Bhv_Chase(); return;
         case States.STATE_ATTACK: Bhv_Attack(); return;
         case States.STATE_PLAYER_SPOTTED: Bhv_PlayerSpotted(); return;
      }
   }

   private void Bhv_Idle()
   {
      if (PositionUtils.IsPositionInsideFieldOfSight(player.transform.position, transform, sightZoneRadius, sightZoneAngle))
      {
         animator.SetBool("PlayerInSightRange", true);
         SetState(States.STATE_PLAYER_SPOTTED);
      }
   }

   private void Bhv_Chase()
   {
      navMeshAgent.SetDestination(player.transform.position);
      float horizontalDistanceToPlayer = Vector3.Distance(transform.position, player.transform.position);

      if (!PositionUtils.IsPositionInsideFieldOfSight(player.transform.position, transform, sightZoneRadius, sightZoneAngle))
      {
         animator.SetBool("PlayerInSightRange", false);
         SetState(States.STATE_IDLE);
         StopAtDistance(stopDistanceWhenPlayerLost);
      }

      if (PositionUtils.IsPositionInsideFieldOfSight(player.transform.position, transform, attackZoneRadius, attackZoneAngle))
      {
         SetState(States.STATE_ATTACK);
         animator.SetTrigger("PlayerInAttackRange");
         StopAtDistance(0.2f);
      }
   }

   private void StopAtDistance(float dist)
   {
      Vector3 stopDistVector = new(0, 0, dist);
      navMeshAgent.SetDestination(transform.position + (transform.rotation * stopDistVector)); ;
   }


   private void Bhv_Attack()
   {
      if (stateCounter >= attackLength)
      {
         SetState(States.STATE_CHASE);
      }
   }

   private void Bhv_PlayerSpotted()
   {
      if (stateCounter >= playerSpottedReactionLength)
      {
         SetState(States.STATE_CHASE);
      }
   }


   void OnDrawGizmosSelected()
   {
      GizmoShapesUtility.DrawWireDisk(transform.position, attackZoneRadius, Color.red);
      GizmoShapesUtility.DrawWireDisk(transform.position, sightZoneRadius, Color.yellow);
      if (Application.isPlaying)
      {
         GizmoShapesUtility.DrawWireFieldOfSight(transform, sightZoneRadius, sightZoneAngle, Color.yellow);
         GizmoShapesUtility.DrawWireFieldOfSight(transform, attackZoneRadius, attackZoneAngle, Color.red);
      }
   }
}
