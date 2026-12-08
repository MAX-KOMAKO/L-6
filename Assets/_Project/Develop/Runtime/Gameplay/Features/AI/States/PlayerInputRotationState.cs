using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
using Assets._Project.Develop.Runtime.Gameplay.Features.MovementFeature;
using Assets._Project.Develop.Runtime.Utilities.Conditions;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Develop.Runtime.Utilities.StateMachineCore;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AI.States
{
    public class PlayerInputRotationState : State, IUpdatableState
    {
        private readonly IInputService _inputService;
        private readonly float _sensitivity;
        private readonly ICondition _canRotate;
        private readonly ICondition _canStartAttack;
        private readonly ReactiveVariable<bool> _inAttackProcess;
        private readonly ReactiveEvent _startAttackRequest;
        private readonly ReactiveVariable<Vector3> _movementDirection;
        private readonly ReactiveVariable<Vector3> _rotationDirection;
        private readonly RotationDelta _rotationDelta;

        public PlayerInputRotationState(Entity entity, IInputService inputService, float sensitivity)
        {
            if (float.IsFinite(sensitivity) == false || sensitivity < 0f)
                throw new ArgumentOutOfRangeException(nameof(sensitivity));

            _inputService = inputService;
            _sensitivity = sensitivity;
            _canRotate = entity.CanRotate;
            _canStartAttack = entity.CanStartAttack;
            _inAttackProcess = entity.InAttackProcess;
            _startAttackRequest = entity.StartAttackRequest;
            _movementDirection = entity.MoveDirection;
            _rotationDirection = entity.RotationDirection;
            _rotationDelta = entity.RotationDeltaC;
        }

        public void Update(float deltaTime)
        {
            PlayerMovementCommands.Clear(_movementDirection, _rotationDirection, _rotationDelta);

            if (_inAttackProcess.Value)
                return;

            if (_inputService.IsAttackPressed && _canStartAttack.Evaluate())
            {
                _startAttackRequest.Invoke();
                return;
            }

            if (_canRotate.Evaluate())
                _rotationDelta.Value = _inputService.MouseHorizontalDelta * _sensitivity;
        }

        public override void Exit()
        {
            base.Exit();

            PlayerMovementCommands.Clear(_movementDirection, _rotationDirection, _rotationDelta);
        }
    }
}
