using UnityEngine;

public class TriggerRangeGizmo : MonoBehaviour
{
    [SerializeField]
    private Color gizmoColor = new Color(1f, 0f, 0f, 0.25f);

    private BoxCollider boxCollider;

    private void OnDrawGizmos()
    {
        if (boxCollider == null)
        {
            boxCollider = GetComponent<BoxCollider>();
        }

        if (boxCollider == null)
            return;

        Gizmos.color = gizmoColor;

        Matrix4x4 oldMatrix = Gizmos.matrix;

        Gizmos.matrix = transform.localToWorldMatrix;

        Gizmos.DrawCube(
            boxCollider.center,
            boxCollider.size);

        Gizmos.color = Color.red;

        Gizmos.DrawWireCube(
            boxCollider.center,
            boxCollider.size);

        Gizmos.matrix = oldMatrix;
    }
}