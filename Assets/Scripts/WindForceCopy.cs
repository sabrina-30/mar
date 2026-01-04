using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
public class WindForceCopy : MonoBehaviour
{
    public float force;
    public Vector3 direction = Vector3.forward;


    private MeshFilter meshFilter;


    void Start()
    {
        meshFilter = GetComponent<MeshFilter>();
        Debug.Log(meshFilter);
    }

    void OnTriggerStay(Collider other)
    {
        if (other.attachedRigidbody != null)
        {
            other.attachedRigidbody.AddForce(direction.normalized * force);
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.gray;
        
        Gizmos.DrawWireCube(transform.position, transform.rotation * transform.localScale);
        if(meshFilter){
           // Gizmos.DrawMesh(meshFilter.mesh);
            //Gizmos.DrawWireMesh(meshFilter.mesh);
        }
    }
}