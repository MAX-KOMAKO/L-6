using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Utilities.Conditions;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AI.States
{
    internal sealed class TeleportAttempt
    {
        private const string InvalidMaxEnergy = "Максимальная энергия должна быть конечной и положительной.";
        private const string InvalidEnergy = "Текущая энергия должна находиться в диапазоне от нуля до максимума.";
        private const string InvalidCost = "Стоимость телепортации должна быть конечной и неотрицательной.";
        private const string InvalidRadius = "Радиус автоматической телепортации должен быть конечным и положительным.";
        private const string InvalidPosition = "Текущая позиция Teleporter должна быть конечной.";

        private readonly ITeleportDestinationSelector _destinationSelector;
        private readonly Rigidbody _rigidbody;
        private readonly ReactiveVariable<float> _radius;
        private readonly ReactiveVariable<float> _energy;
        private readonly ReactiveVariable<float> _maxEnergy;
        private readonly ReactiveVariable<float> _cost;
        private readonly ICompositeCondition _canTeleport;
        private readonly ReactiveEvent<Vector3> _teleportRequest;

        public TeleportAttempt(Entity entity, ITeleportDestinationSelector destinationSelector)
        {
            _destinationSelector = destinationSelector;
            _rigidbody = entity.Rigidbody;
            _radius = entity.TeleportRadius;
            _energy = entity.CurrentEnergy;
            _maxEnergy = entity.MaxEnergy;
            _cost = entity.TeleportEnergyCost;
            _canTeleport = entity.CanTeleport;
            _teleportRequest = entity.TeleportRequest;
        }

        public bool CanAttempt(float? minimumEnergyFraction = null)
        {
            float maxEnergy = _maxEnergy.Value;
            float energy = _energy.Value;
            float cost = _cost.Value;
            float radius = _radius.Value;

            if (float.IsFinite(maxEnergy) == false || maxEnergy <= 0)
                throw new ArgumentOutOfRangeException(nameof(Entity.MaxEnergy), maxEnergy, InvalidMaxEnergy);

            if (float.IsFinite(energy) == false || energy < 0 || energy > maxEnergy)
                throw new ArgumentOutOfRangeException(nameof(Entity.CurrentEnergy), energy, InvalidEnergy);

            if (float.IsFinite(cost) == false || cost < 0)
                throw new ArgumentOutOfRangeException(nameof(Entity.TeleportEnergyCost), cost, InvalidCost);

            if (float.IsFinite(radius) == false || radius <= 0)
                throw new ArgumentOutOfRangeException(nameof(Entity.TeleportRadius), radius, InvalidRadius);

            if (minimumEnergyFraction.HasValue && energy <= maxEnergy * minimumEnergyFraction.Value)
                return false;

            return _canTeleport.Evaluate();
        }

        public void RequestTeleport()
        {
            Vector3 position = _rigidbody.position;

            if (float.IsFinite(position.x) == false || float.IsFinite(position.y) == false || float.IsFinite(position.z) == false)
                throw new InvalidOperationException(InvalidPosition);

            if (_destinationSelector.TrySelectDestination(position, _radius.Value, out Vector3 destination))
                _teleportRequest.Invoke(destination);
        }
    }
}
