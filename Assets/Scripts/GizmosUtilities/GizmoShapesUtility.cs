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


   

}
