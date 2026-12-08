using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AI
{
    internal sealed class TeleportBrain : IBrain
    {
        private const string InvalidDeltaTime = "Время кадра должно быть конечным и неотрицательным.";

        private readonly Entity _entity;
        private readonly IBrain _brain;

        private bool _hasFailed;

        public TeleportBrain(Entity entity, IBrain brain)
        {
            _entity = entity;
            _brain = brain;
        }

        public void Enable() => _brain.Enable();

        public void Disable() => _brain.Disable();

        public void Dispose() => _brain.Dispose();

        public void Update(float deltaTime)
        {
            if (_hasFailed || _entity.IsInit == false)
                return;

            try
            {
                if (float.IsFinite(deltaTime) == false || deltaTime < 0)
                    throw new ArgumentOutOfRangeException(nameof(deltaTime), deltaTime, InvalidDeltaTime);

                _brain.Update(deltaTime);
            }
            catch (Exception exception)
            {
                _hasFailed = true;
                Debug.LogException(exception);
            }
        }
    }
}
