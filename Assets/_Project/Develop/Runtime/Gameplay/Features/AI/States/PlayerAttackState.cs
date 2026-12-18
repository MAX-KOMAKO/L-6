using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.MovementFeature;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Develop.Runtime.Utilities.StateMachineCore;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AI.States
{
    public class PlayerAttackState : State, IUpdatableState
    {
        private readonly ReactiveEvent _startAttackRequest;
        private readonly ReactiveVariable<Vector3> _movementDirection;
        private readonly ReactiveVariable<Vector3> _rotationDirection;
        private readonly RotationDelta _rotationDelta;

        public PlayerAttackState(Entity entity)
        {
            _startAttackRequest = entity.StartAttackRequest;
            _movementDirection = entity.MoveDirection;
            _rotationDirection = entity.RotationDirection;
            _rotationDelta = entity.RotationDeltaC;
        }

        public override void Enter()
        {
            base.Enter();

            _startAttackRequest.Invoke();
        }

        public void Update(float deltaTime)
            => PlayerMovementCommands.Clear(_movementDirection, _rotationDirection, _rotationDelta);

        public override void Exit()
        {
            base.Exit();

            PlayerMovementCommands.Clear(_movementDirection, _rotationDirection, _rotationDelta);
        }
    }
}
