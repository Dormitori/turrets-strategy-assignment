using UnityEngine;

public class AccelerationMovePattern : IMovePattern
{
    private Vector3 _acceleration;

    public AccelerationMovePattern(Vector3 acceleration)
    {
        _acceleration = acceleration;
    }

    public Vector3 GetPosition(float initialTime, float currentTime, Vector3 initialPosition, Vector3 initialVelocity)
    {
        var t = currentTime - initialTime;
        return initialPosition + initialVelocity * t + _acceleration * (0.5f * t * t);
    }

    public (float?, Vector3?) GetTimeAndVelocityToHitTarget(
        float initialVelocityMagnitude,
        Vector3 initialPosition,
        Vector3 targetPosition
    )
    {
        var xHat = targetPosition - initialPosition;
        var a = _acceleration.sqrMagnitude / 4f;
        var b = -1f * Vector3.Dot(xHat, _acceleration) - initialVelocityMagnitude * initialVelocityMagnitude;
        var c = xHat.sqrMagnitude;

        var desc = b * b - 4 * a * c;
        if (desc < 0.0f)
            return (null, null);
        
        var root = (-b + Mathf.Sqrt(desc)) / (2 * a);
        var time = Mathf.Sqrt(root);

        var requiredVelocityVector = (xHat - _acceleration * (time * time) / 2f) / time;
        return (time, requiredVelocityVector);
    }
}