using UnityEngine;

public interface IMovePattern
{
    public Vector3 GetPosition(float initialTime, float currentTime, Vector3 initialPosition, Vector3 initialVelocity);

    public (float?, Vector3?) GetTimeAndVelocityToHitTarget(
        float initialVelocityMagnitude,
        Vector3 initialPosition,
        Vector3 targetPosition
    );
}