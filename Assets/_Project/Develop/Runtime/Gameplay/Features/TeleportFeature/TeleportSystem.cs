using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using Assets._Project.Develop.Runtime.Utilities.Conditions;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.TeleportFeature
{
    public class TeleportSystem : IInitializableSystem, IDisposableSystem
    {
        private const double RadiusTolerance = 0.0001;

        private const string InvalidNonNegativeValue = "Значение должно быть конечным и неотрицательным.";
        private const string InvalidMaxEnergy = "Максимальная энергия должна быть конечной и положительной.";
        private const string InvalidCurrentEnergy = "Текущая энергия должна находиться в диапазоне от нуля до максимума.";
        private const string InvalidDestination = "Координаты назначения должны быть конечными.";
        private const string InvalidPosition = "Текущая позиция Teleporter должна быть конечной.";
        private const string DestinationOutsideRadius = "Точка назначения находится за пределами радиуса телепортации.";

        private Rigidbody _rigidbody;

        private ReactiveVariable<float> _currentEnergy;
        private ReactiveVariable<float> _maxEnergy;
        private ReactiveVariable<float> _energyCost;
        private ReactiveVariable<float> _teleportRadius;

        private ICompositeCondition _canTeleport;

        private ReactiveEvent<Vector3> _teleportEvent;
        private IDisposable _teleportRequestSubscription;

        public void OnInit(Entity entity)
        {
            _rigidbody = entity.Rigidbody;
            _currentEnergy = entity.CurrentEnergy;
            _maxEnergy = entity.MaxEnergy;
            _energyCost = entity.TeleportEnergyCost;
            _teleportRadius = entity.TeleportRadius;
            _canTeleport = entity.CanTeleport;
            _teleportEvent = entity.TeleportEvent;
            _teleportRequestSubscription = entity.TeleportRequest.Subscribe(OnTeleportRequest);
        }

        public void OnDispose()
        {
            _teleportRequestSubscription.Dispose();
        }

        private void OnTeleportRequest(Vector3 destination)
        {
            float teleportRadius = _teleportRadius.Value;
            float energyCost = _energyCost.Value;
            float currentEnergy = _currentEnergy.Value;

            ValidateNonNegative(teleportRadius, nameof(Entity.TeleportRadius));
            ValidateNonNegative(energyCost, nameof(Entity.TeleportEnergyCost));
            ValidateEnergy(currentEnergy, _maxEnergy.Value);

            Vector3 position = _rigidbody.position;
            ValidateDestination(position, destination, teleportRadius);

            if (_canTeleport.Evaluate() == false)
                return;

            _currentEnergy.Value = currentEnergy - energyCost;
            _rigidbody.position = new Vector3(destination.x, position.y, destination.z);

            _teleportEvent.Invoke(_rigidbody.position);
        }

        private static void ValidateNonNegative(float value, string parameterName)
        {
            if (float.IsFinite(value) == false || value < 0)
                throw new ArgumentOutOfRangeException(parameterName, value, InvalidNonNegativeValue);
        }

        private static void ValidateEnergy(float currentEnergy, float maxEnergy)
        {
            if (float.IsFinite(maxEnergy) == false || maxEnergy <= 0)
                throw new ArgumentOutOfRangeException(nameof(Entity.MaxEnergy), maxEnergy, InvalidMaxEnergy);

            if (float.IsFinite(currentEnergy) == false || currentEnergy < 0 || currentEnergy > maxEnergy)
                throw new ArgumentOutOfRangeException(nameof(Entity.CurrentEnergy), currentEnergy, InvalidCurrentEnergy);
        }

        private static void ValidateDestination(Vector3 position, Vector3 destination, float teleportRadius)
        {
            if (IsFinite(destination) == false)
                throw new ArgumentOutOfRangeException(nameof(destination), destination, InvalidDestination);

            if (IsFinite(position) == false)
                throw new InvalidOperationException(InvalidPosition);

            double horizontalOffset = (double)destination.x - position.x;
            double longitudinalOffset = (double)destination.z - position.z;
            double squaredDistance = horizontalOffset * horizontalOffset + longitudinalOffset * longitudinalOffset;
            double allowedDistance = teleportRadius + RadiusTolerance;

            if (squaredDistance > allowedDistance * allowedDistance)
                throw new ArgumentOutOfRangeException(nameof(destination), destination, DestinationOutsideRadius);
        }

        private static bool IsFinite(Vector3 position)
            => float.IsFinite(position.x) && float.IsFinite(position.y) && float.IsFinite(position.z);
    }
}
