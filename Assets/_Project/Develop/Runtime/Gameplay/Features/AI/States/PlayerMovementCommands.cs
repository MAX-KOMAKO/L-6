using Assets._Project.Develop.Runtime.Gameplay.Features.MovementFeature;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AI.States
{
    internal static class PlayerMovementCommands
    {
        public static void Clear(
            ReactiveVariable<Vector3> movementDirection,
            ReactiveVariable<Vector3> rotationDirection,
            RotationDelta rotationDelta)
        {
            movementDirection.Value = Vector3.zero;
            rotationDirection.Value = Vector3.zero;
            rotationDelta.Value = 0f;
        }
    }
}
