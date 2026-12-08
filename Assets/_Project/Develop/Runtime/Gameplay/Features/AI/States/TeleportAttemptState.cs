using Assets._Project.Develop.Runtime.Utilities.StateMachineCore;
using System;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AI.States
{
    internal sealed class TeleportAttemptState : State, IUpdatableState
    {
        private const string InvalidInterval = "Интервал попытки должен быть конечным и положительным.";

        private readonly TeleportAttempt _attempt;
        private readonly float _interval;

        private double _elapsedTime;

        public TeleportAttemptState(TeleportAttempt attempt, float interval)
        {
            if (float.IsFinite(interval) == false || interval <= 0)
                throw new ArgumentOutOfRangeException(nameof(interval), interval, InvalidInterval);

            _attempt = attempt;
            _interval = interval;
        }

        public void Update(float deltaTime)
        {
            _elapsedTime += deltaTime;

            if (_elapsedTime < _interval)
                return;

            _elapsedTime %= _interval;

            if (_attempt.CanAttempt())
                _attempt.RequestTeleport();
        }
    }
}
