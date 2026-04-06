using UnityEngine;

/// <summary>
/// Implemented by any game object that can move in world space.
/// </summary>
public interface IMoveable
{
    float MoveSpeed { get; }

    /// <summary>Move in the given normalised world-space direction.</summary>
    void Move(Vector3 direction);

    /// <summary>Stop all movement.</summary>
    void Stop();
}

