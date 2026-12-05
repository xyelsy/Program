using System.Collections.Generic;
using UnityEngine;

public class Enemypath : MonoBehaviour
{
    [Tooltip("路径点，按顺序排列。也可用右键菜单自动收集子物体")]
    public List<Transform> waypoints = new List<Transform>();

    [ContextMenu("从子物体收集路径点")]
    public void CollectFromChildren()
    {
        waypoints.Clear();
        foreach (Transform child in transform)
            waypoints.Add(child);
    }

    //private void OnDrawGizmos()
    //{
    //    if (waypoints == null || waypoints.Count == 0) return;

    //    Gizmos.color = Color.cyan;
    //    for (int i = 0; i < waypoints.Count; i++)
    //    {
    //        if (waypoints[i] == null) continue;
    //        Gizmos.DrawWireSphere(waypoints[i].position, 0.25f);
    //        if (i < waypoints.Count - 1 && waypoints[i + 1] != null)
    //            Gizmos.DrawLine(waypoints[i].position, waypoints[i + 1].position);
    //    }
    //}
}