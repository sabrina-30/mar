using UnityEditor;
using UnityEngine;

public class GizmoShapesUtility
{
   private const float GIZMO_DISK_THICKNESS = 0.00f;

   public static void GizmoDrawWireDisk(Vector3 position, float radius, Color color)
   {
      Color oldColor = Gizmos.color;
      Gizmos.color = color;
      Matrix4x4 oldMatrix = Gizmos.matrix;
      Gizmos.matrix = Matrix4x4.TRS(position, Quaternion.identity, new Vector3(1, GIZMO_DISK_THICKNESS, 1));
      Gizmos.DrawWireSphere(Vector3.zero, radius);
      Gizmos.matrix = oldMatrix;
      Gizmos.color = oldColor;
   }

   public static void DrawWireDisk(Vector3 position, float radius, Color color)
   {
      Color memorizeColor = Handles.color;
      Handles.color = color;
      Handles.DrawWireDisc(position, Vector3.up, radius);
      Handles.color = memorizeColor;
   }

   public static void DrawWireFieldOfSight(in Transform transform, float sightZoneRadius, float sightZoneAngle, Color color)
   {
      Vector3 sightZoneRadiusVector = new(0f, 0f, sightZoneRadius);
      Vector3 sightZoneLeftEdge = transform.position + (transform.rotation * Quaternion.Euler(new(0, -sightZoneAngle / 2, 0)) * sightZoneRadiusVector);
      Vector3 sightZoneRightEdge = transform.position + (transform.rotation * Quaternion.Euler(new(0, sightZoneAngle / 2, 0)) * sightZoneRadiusVector);

      Color memorizeColor = Gizmos.color;
      Gizmos.color = color;

      Gizmos.DrawLine(transform.position, sightZoneLeftEdge);
      Gizmos.DrawLine(transform.position, sightZoneRightEdge);

      Gizmos.color = memorizeColor;
   }


}
