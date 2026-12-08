using Assets._Project.Develop.Runtime.Utilities.StateMachineCore;
using System;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AI.States
{
    internal sealed class TargetTeleportAttemptState : State, IUpdatableState
    {
        private readonly Action<float> _advanceTime;
        private readonly Func<bool> _canAttempt;
        private readonly TeleportAttempt _attempt;

        public TargetTeleportAttemptState(Action<float> advanceTime, Func<bool> canAttempt, TeleportAttempt attempt)
        {
            _advanceTime = advanceTime;
            _canAttempt = canAttempt;
            _attempt = attempt;
        }

        public void Update(float deltaTime)
        {
            _advanceTime.Invoke(deltaTime);

            if (_canAttempt.Invoke())
                _attempt.RequestTeleport();
        }
    }
}
