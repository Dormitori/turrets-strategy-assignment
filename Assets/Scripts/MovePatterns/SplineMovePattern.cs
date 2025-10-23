using System.Collections.Generic;
using UnityEngine;

public class SplineMovePattern : IMovePattern
{
    private readonly Vector3[] _interpolationPoints;
    private float _duration;

    public SplineMovePattern(IEnumerable<Vector3> points, float duration)
    {
        _interpolationPoints = new List<Vector3>(points).ToArray();
        _duration = duration;
    }

    public Vector3 GetPosition(float initialTime, float currentTime, Vector3 initialPosition, Vector3 initialVelocity)
    {
        var t = Mathf.Clamp01((currentTime - initialTime) / _duration);
        return CatmullRomSpline(_interpolationPoints, t);
    }

    public (float?, Vector3?) GetTimeAndVelocityToHitTarget(float initialVelocityMagnitude, Vector3 initialPosition,
        Vector3 targetPosition)
    {
        throw new System.NotImplementedException();
    }

    private static Vector3 CatmullRomSpline(Vector3[] points, float t)
    {
        var numSections = points.Length - 3;

        var actualT = t * numSections;
        var idx = Mathf.Min(Mathf.FloorToInt(actualT), numSections - 1);
        var localT = actualT - idx;

        var p0 = points[idx];
        var p1 = points[idx + 1];
        var p2 = points[idx + 2];
        var p3 = points[idx + 3];

        return 0.5f * (
            2f * p1 +
            (p2 - p0) * localT +
            (2f * p0 - 5f * p1 + 4f * p2 - p3) * (localT * localT) +
            (-p0 + 3f * p1 - 3f * p2 + p3) * (localT * localT * localT)
        );
    }
}