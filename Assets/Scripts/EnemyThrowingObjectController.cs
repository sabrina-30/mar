using UnityEngine;
using UnityEngine.AI;
using System;
using Unity.VisualScripting;

public class EnemyThrowingObjectController : MonoBehaviour
{
   // Reference to the player's transform.
   public Transform player;

   public int objThrowRadius = 9;

   public GameObject throwingObjectPrefab;

   public float throwingForce = 500f;

   public float remainningTime = 5f;

   public Vector3 localThrownObjSpanwPos = new (0.6f, 0.2f, 1.0f);

   public GameObject enemyBody;

   // Reference to the NavMeshAgent component for pathfinding.
   private NavMeshAgent navMeshAgent;

   private float lastTimeAttacked;



   // Start is called before the first frame update.
   void Start()
   {
      // Get and store the NavMeshAgent component attached to this object.
      navMeshAgent = GetComponent<NavMeshAgent>();

   }

   // Update is called once per frame.
   void Update()
   {
      // If there's a reference to the player...
      if (player != null)
      {
         // Set the enemy's destination to the player's current position.
         navMeshAgent.SetDestination(player.position);
         if (navMeshAgent.remainingDistance <= objThrowRadius)
         {
            navMeshAgent.isStopped = true;
            if (Time.time < lastTimeAttacked + remainningTime)
            {
               return;
            }

            lastTimeAttacked = Time.time;
            ThrowObject();

         }
         else
         {
            navMeshAgent.isStopped = false;
         }
      }
   }

   private void ThrowObject()
   {      
      GameObject thrownObj = Instantiate(throwingObjectPrefab);
      thrownObj.transform.position = enemyBody.transform.position + (enemyBody.transform.rotation * localThrownObjSpanwPos);

      Rigidbody thrownObjRb = thrownObj.GetComponent<Rigidbody>();
      Vector3 directionTowardsPlayer = (player.position - thrownObj.transform.position).normalized;
      thrownObjRb.AddForce(directionTowardsPlayer * throwingForce, ForceMode.Impulse);
      Destroy(thrownObj, 2f);
   }
}
