using UnityEngine;
using System.Collections.Generic;
using System.Linq;
static class RopeMath {
        public static Vector2 GetClosestColliderPointFromRaycastHit(RaycastHit2D hit, CompositeCollider2D polyCollider) {
        var allPaths = new List<Vector2>();

        for (var i = 0; i < polyCollider.pathCount; i++) {
            var pPoints = new Vector2[polyCollider.GetPathPointCount(i)];
            polyCollider.GetPath(i, pPoints);
            allPaths.AddRange(pPoints);
        }
        Debug.Log(allPaths.Count);

        return allPaths.OrderBy(
            path => Vector2.Distance(hit.point, polyCollider.transform.TransformPoint(path))
        ).FirstOrDefault();
    }
}