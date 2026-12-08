using Assets._Project.Develop.Runtime.Utilities.StateMachineCore;
using System;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AI.States
{
    internal sealed class TeleportWaitingState : State, IUpdatableState
    {
        private readonly Action<float> _advanceTime;

        public TeleportWaitingState(Action<float> advanceTime)
        {
            _advanceTime = advanceTime;
        }

        public void Update(float deltaTime) => _advanceTime.Invoke(deltaTime);
    }
}
