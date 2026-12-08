using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.MovementFeature;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Develop.Runtime.Utilities.StateMachineCore;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AI.States
{
    public class PlayerInputMovementState : State, IUpdatableState
    {
        private readonly Func<Vector3> _getAllowedDirection;
        private readonly ReactiveVariable<Vector3> _movementDirection;
        private readonly ReactiveVariable<Vector3> _rotationDirection;
        private readonly RotationDelta _rotationDelta;

        public PlayerInputMovementState(
            Entity entity,
            Func<Vector3> getAllowedDirection)
        {
            _getAllowedDirection = getAllowedDirection;
            _movementDirection = entity.MoveDirection;
            _rotationDirection = entity.RotationDirection;
            _rotationDelta = entity.RotationDeltaC;
        }

        public void Update(float deltaTime)
        {
            Vector3 direction = _getAllowedDirection();
            _movementDirection.Value = direction;
            _rotationDirection.Value = direction;
            _rotationDelta.Value = 0f;
        }

        public override void Exit()
        {
            base.Exit();

            PlayerMovementCommands.Clear(_movementDirection, _rotationDirection, _rotationDelta);
        }
    }
}
