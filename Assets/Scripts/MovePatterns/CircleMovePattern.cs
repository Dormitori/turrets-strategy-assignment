using UnityEngine;

public class CircleMovePattern : IMovePattern
{
    private Vector3 _center;
    private float _radius;
    private float _angularVelocity;
    private float _initialAngle;
    private Vector3 _planeNormal;

    public CircleMovePattern(Vector3 center, Vector3 initialPosition, float angularVelocity)
    {
        _center = center;
        Vector3 fromCenter = initialPosition - center;
        _radius = fromCenter.magnitude;
        _initialAngle = Mathf.Atan2(fromCenter.z, fromCenter.x);
        _angularVelocity = angularVelocity;
    }

    public Vector3 GetPosition(float initialTime, float currentTime, Vector3 initialPosition, Vector3 initialVelocity)
    {
        var t = currentTime - initialTime;
        var currentAngle = _initialAngle + _angularVelocity * t;
        var x = _center.x + _radius * Mathf.Cos(currentAngle);
        var z = _center.z + _radius * Mathf.Sin(currentAngle);
        var y = initialPosition.y;
        return new Vector3(x, y, z);
    }

    public (float?, Vector3?) GetTimeAndVelocityToHitTarget(float initialVelocityMagnitude, Vector3 initialPosition,
        Vector3 targetPosition)
    {
        throw new System.NotImplementedException();
    }
}