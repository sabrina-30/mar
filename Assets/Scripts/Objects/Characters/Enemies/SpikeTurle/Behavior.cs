using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

[RequireComponent(typeof(NavMeshAgent))]
public class Enemy0_movement : MonoBehaviour
{

   private enum States
   {
      STATE_IDLE,
      STATE_MOVE,
      STATE_CHASE
   }

   [Range(0, 20)]
   public float attackZoneHorizontalRadius = 4f; //Rayon dans lequel l'ennemi tentera une attaque aupres du joueur    

   [Range(0, 20)]
   public float sightZoneRadius = 8f;

   [Range(0, 360)]
   public float sightZoneAngle = 90f;

   private Vector3 sightZoneLeftEdge;
   private Vector3 sightZoneRightEdge;

   // Reference to the player's transform.
   private GameObject player;

   // Reference to the NavMeshAgent component for pathfinding.
   private NavMeshAgent navMeshAgent;

   private States states = States.STATE_IDLE;

   // Start is called before the first frame update.
   void Start()
   {
      player = GameObject.FindGameObjectWithTag("Player");
      if (player == null)
      {
         Destroy(this); //Si pas de joueur a viser, destruction immediate
      }

      sightZoneLeftEdge = transform.position;
      sightZoneRightEdge = transform.position;

      navMeshAgent = GetComponent<NavMeshAgent>();
   }

   // Update is called once per frame.
   void Update()
   {
      if (player == null) return;

      UpdateSightZone();
      UpdateBehavior();

   }

   private void UpdateBehavior()
   {
      if (IsPlayerInsideFieldOfSight())
      {
         navMeshAgent.SetDestination(player.transform.position);
         float horizontalDistanceToPlayer = Vector3.Distance(transform.position, player.transform.position);
    
         if (horizontalDistanceToPlayer < attackZoneHorizontalRadius)
         {
            //Attack
         }
      }

   }

   private bool IsPlayerInsideFieldOfSight()
   {
      if (Vector3.Distance(player.transform.position, transform.position) >= sightZoneRadius) return false;

      float playerAngleFromEnemy = Vector3.Angle(transform.forward, PlayerDirectionFromEnemy());

      return playerAngleFromEnemy < sightZoneAngle / 2;
   }

   private Vector3 PlayerDirectionFromEnemy()
   {
      return (player.transform.position - transform.position).normalized;
   }

   private void UpdateSightZone()
   {
      Vector3 sightZoneRadiusVector = new(0f, 0f, sightZoneRadius);
      sightZoneLeftEdge = transform.position + (transform.rotation * Quaternion.Euler(new(0, -sightZoneAngle / 2, 0)) * sightZoneRadiusVector);
      sightZoneRightEdge = transform.position + (transform.rotation * Quaternion.Euler(new(0, sightZoneAngle / 2, 0)) * sightZoneRadiusVector);
   }

   private void Attack()
   {

   }

   void OnDrawGizmosSelected()
   {
      GizmoShapesUtility.DrawWireDisk(transform.position, attackZoneHorizontalRadius, Color.red);

      GizmoShapesUtility.DrawWireDisk(transform.position, sightZoneRadius, Color.green);
      if (Application.isPlaying)
      {
         Gizmos.color = Color.green;
         Gizmos.DrawLine(transform.position, sightZoneLeftEdge);
         Gizmos.DrawLine(transform.position, sightZoneRightEdge);
      }

   }


}
