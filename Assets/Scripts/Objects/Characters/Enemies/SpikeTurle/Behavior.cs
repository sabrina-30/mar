using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Enemy0_movement : MonoBehaviour
{

   public float attackZoneHorizontalRadius = 6f; //Rayon dans lequel l'ennemi tentera une attaque aupres du joueur    


   // Reference to the player's transform.
   private GameObject player;

   // Reference to the NavMeshAgent component for pathfinding.
   private NavMeshAgent navMeshAgent;


   // Start is called before the first frame update.
   void Start()
   {
      player = GameObject.FindGameObjectWithTag("Player");
      if (player == null)
      {
         Destroy(this); //Si pas de joueur a viser, destruction immediate
      }

      navMeshAgent = GetComponent<NavMeshAgent>();
   }

   // Update is called once per frame.
   void Update()
   {
      if (player != null)
      {
         // Set the enemy's destination to the player's current position.
         navMeshAgent.SetDestination(player.transform.position);
      }
   }


   private void UpdateBehavior()
   {

      float horizontalDistanceToPlayer = Vector3.Distance(transform.position, player.transform.position);

      if (horizontalDistanceToPlayer < attackZoneHorizontalRadius)
      {

      }

   }

   private void Attack()
   {

   }

   void OnDrawGizmosSelected()
   {
      GizmoShapesUtility.GizmoDrawWireDisk(transform.position, attackZoneHorizontalRadius, Color.red);
   }


}
