using UnityEngine;

public class StraightMovePattern : IMovePattern
{
    public Vector3 GetPosition(float initialTime, float currentTime, Vector3 initialPosition, Vector3 initialVelocity)
    {
        var t = currentTime - initialTime;
        return initialPosition + initialVelocity * t;
    }
    
    public (float?, Vector3?) GetTimeAndVelocityToHitTarget(
        float initialVelocityMagnitude,
        Vector3 initialPosition,
        Vector3 targetPosition
    )
    {
        var velocity = (targetPosition - initialPosition).normalized * initialVelocityMagnitude;
        var time = (targetPosition - initialPosition).magnitude / initialVelocityMagnitude;
        return (time, velocity);
    }
}