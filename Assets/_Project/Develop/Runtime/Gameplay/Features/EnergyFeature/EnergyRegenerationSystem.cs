using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using Assets._Project.Develop.Runtime.Utilities.Conditions;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.EnergyFeature
{
    public class EnergyRegenerationSystem : IInitializableSystem, IUpdatableSystem
    {
        private const string InvalidParameterFormat = "Регенерация энергии приостановлена: недопустимое значение {0}.";

        private const float MaximumRegenerationFraction = 1f;
        private const int FirstElapsedIntervalCount = 1;

        private readonly HashSet<string> _reportedInvalidParameters = new();

        private ReactiveVariable<float> _maxEnergy;
        private ReactiveVariable<float> _currentEnergy;

        private ReactiveVariable<float> _regenerationInterval;
        private ReactiveVariable<float> _remainingTime;
        private ReactiveVariable<float> _regenerationFraction;

        private ICompositeCondition _canRegenerateEnergy;

        public void OnInit(Entity entity)
        {
            _maxEnergy = entity.MaxEnergy;
            _currentEnergy = entity.CurrentEnergy;
            _regenerationInterval = entity.EnergyRegenerationInitialTime;
            _remainingTime = entity.EnergyRegenerationCurrentTime;
            _regenerationFraction = entity.EnergyRegenerationFraction;
            _canRegenerateEnergy = entity.CanRegenerateEnergy;

            float interval = _regenerationInterval.Value;

            if (IsValidInterval(interval) == false)
            {
                ReportInvalidParameter(nameof(Entity.EnergyRegenerationInitialTime));
                return;
            }

            _remainingTime.Value = interval;
        }

        public void OnUpdate(float deltaTime)
        {
            if (_canRegenerateEnergy.Evaluate() == false)
                return;

            float interval = _regenerationInterval.Value;
            float regenerationFraction = _regenerationFraction.Value;
            float maxEnergy = _maxEnergy.Value;
            float currentEnergy = _currentEnergy.Value;
            float timer = _remainingTime.Value;

            string invalidParameter = GetInvalidParameter(
                deltaTime,
                interval,
                regenerationFraction,
                maxEnergy,
                currentEnergy,
                timer);

            if (invalidParameter != null)
            {
                ReportInvalidParameter(invalidParameter);
                return;
            }

            _reportedInvalidParameters.Clear();

            if (timer == 0)
                timer = interval;

            double remainingTime = (double)timer - deltaTime;

            if (remainingTime > 0)
            {
                _remainingTime.Value = (float)remainingTime;
                return;
            }

            double elapsedIntervals = FirstElapsedIntervalCount + Math.Floor(-remainingTime / interval);
            double restoredEnergy = elapsedIntervals * maxEnergy * regenerationFraction;

            _remainingTime.Value = (float)(interval + remainingTime % interval);
            _currentEnergy.Value = (float)Math.Min(maxEnergy, currentEnergy + restoredEnergy);
        }

        private void ReportInvalidParameter(string parameterName)
        {
            if (_reportedInvalidParameters.Add(parameterName) == false)
                return;

            string message = string.Format(InvalidParameterFormat, parameterName);
            Debug.LogError(message);
        }

        private static string GetInvalidParameter(
            float deltaTime,
            float interval,
            float regenerationFraction,
            float maxEnergy,
            float currentEnergy,
            float timer)
        {
            if (float.IsFinite(deltaTime) == false || deltaTime < 0)
                return nameof(deltaTime);

            if (IsValidInterval(interval) == false)
                return nameof(Entity.EnergyRegenerationInitialTime);

            if (float.IsFinite(regenerationFraction) == false ||
                regenerationFraction < 0 || regenerationFraction > MaximumRegenerationFraction)
                return nameof(Entity.EnergyRegenerationFraction);

            if (float.IsFinite(maxEnergy) == false || maxEnergy <= 0)
                return nameof(Entity.MaxEnergy);

            if (float.IsFinite(currentEnergy) == false || currentEnergy < 0 || currentEnergy > maxEnergy)
                return nameof(Entity.CurrentEnergy);

            if (float.IsFinite(timer) == false || timer < 0)
                return nameof(Entity.EnergyRegenerationCurrentTime);

            return null;
        }

        private static bool IsValidInterval(float interval) => float.IsFinite(interval) && interval > 0;
    }
}