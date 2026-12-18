using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Develop.Runtime.Utilities.StateMachineCore;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AI.States
{
    internal sealed class TeleportationState : State, IUpdatableState
    {
        private readonly ITeleportDestinationSelector _destinationSelector;
        private readonly Rigidbody _rigidbody;
        private readonly ReactiveVariable<float> _radius;
        private readonly ReactiveEvent<Vector3> _teleportRequest;

        public TeleportationState(Entity entity, ITeleportDestinationSelector destinationSelector)
        {
            _destinationSelector = destinationSelector;
            _rigidbody = entity.Rigidbody;
            _radius = entity.TeleportRadius;
            _teleportRequest = entity.TeleportRequest;
        }

        public override void Enter()
        {
            base.Enter();

            if (_destinationSelector.TrySelectDestination(_rigidbody.position, _radius.Value, out Vector3 destination))
                _teleportRequest.Invoke(destination);
        }

        public void Update(float deltaTime)
        {
        }
    }
}
